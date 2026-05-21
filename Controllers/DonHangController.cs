using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using BaoCaoCuoiKy.Models;

namespace BaoCaoCuoiKy.Controllers
{
    public class DonHangController : Controller
    {
        private readonly QuanLyNhaHangContext _context;

        public DonHangController(QuanLyNhaHangContext context)
        {
            _context = context;
        }

        // Admin: xem tất cả đơn hàng; Customer: xem lịch sử của mình
        public async Task<IActionResult> Index()
        {
            var role = HttpContext.Session.GetString("UserRole");
            if (role != "Admin") return RedirectToAction("LichSu");

            var allOrders = await _context.DonHangs
                .AsNoTracking()
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(ct => ct.MaMonNavigation)
                .Include(d => d.TenDangNhapNavigation)
                .OrderByDescending(d => d.NgayDat)
                .ToListAsync();

            return View(allOrders);
        }

        // Admin: duyệt đơn hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DuyetDonHang(int id, string returnUrl = "LichSu")
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
                return RedirectToAction("Index", "Home");

            var order = await _context.DonHangs.FindAsync(id);
            if (order != null && order.TrangThaiDonHang == "Chờ xác nhận")
            {
                order.TrangThaiDonHang = "Đã xác nhận";
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã duyệt đơn hàng #{id} thành công!";
            }

            return returnUrl == "Index"
                ? RedirectToAction("Index")
                : RedirectToAction("LichSu");
        }

        // Action hiển thị lịch sử giao dịch
public async Task<IActionResult> LichSu()
{
    var userName = HttpContext.Session.GetString("UserName");
    if (string.IsNullOrEmpty(userName))
    {
        TempData["ErrorMessage"] = "Vui lòng đăng nhập để xem lịch sử giao dịch.";
        return RedirectToAction("Login", "TaiKhoan"); // Nó sẽ đá người dùng về trang Đăng nhập nếu chưa có Session
    }
    // ==========================================

    // Các đoạn code truy vấn database ở phía dưới giữ nguyên:
    var orders = await _context.DonHangs
        .AsNoTracking()
        .Where(d => d.TenDangNhap == userName)
        .Include(d => d.ChiTietDonHangs)
            .ThenInclude(ct => ct.MaMonNavigation)
        .OrderByDescending(d => d.NgayDat)
        .ToListAsync();

    return View(orders);
}

        // Action ThanhToan: Xử lý an toàn bằng Transaction và đồng bộ kiểu dữ liệu decimal
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ThanhToan(string ghiChu)
        {
            var userName = HttpContext.Session.GetString("UserName");

            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToAction("Login", "TaiKhoan");
            }

            var cartItems = await _context.GioHang
                .Where(g => g.TenDangNhap == userName)
                .ToListAsync();

            if (cartItems == null || !cartItems.Any())
            {
                TempData["ErrorMessage"] = "Giỏ hàng của bạn đang trống!";
                return RedirectToAction("Index", "Home");
            }

            using (var transaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var maMonList = cartItems.Select(c => c.MaMon).ToList();
                    var danhSachMonAn = await _context.MonAns
                        .Where(m => m.TrangThai == true) // Chỉ lấy các món đang còn kinh doanh
                        .Where(m => maMonList.Contains(m.MaMon))
                        .ToDictionaryAsync(m => m.MaMon, m => m.GiaBan);

                    decimal tongTien = 0;
                    var danhSachChiTietTam = new List<ChiTietDonHang>();

                    foreach (var item in cartItems)
                    {
                        // Kiểm tra xem món ăn còn tồn tại trong danh sách món đang bán hay không
                        if (!danhSachMonAn.TryGetValue(item.MaMon, out var giaBan))
                        {
                            // Nếu món không tồn tại hoặc đã ngừng bán, hủy transaction và báo lỗi
                            await transaction.RollbackAsync();
                            var monLoi = await _context.MonAns.AsNoTracking().FirstOrDefaultAsync(m => m.MaMon == item.MaMon);
                            TempData["ErrorMessage"] = $"Món ăn '{monLoi?.TenMon ?? item.MaMon}' hiện không còn khả dụng. Vui lòng kiểm tra lại giỏ hàng.";
                            return RedirectToAction("Index", "GioHang");
                        }
                        
                        tongTien += item.SoLuong * giaBan;
                        danhSachChiTietTam.Add(new ChiTietDonHang
                        {
                            MaMon = item.MaMon,
                            SoLuong = item.SoLuong,
                            GiaTaiThoiDiem = giaBan
                        });
                    }

                    var donHang = new DonHang
                    {
                        TenDangNhap = userName,
                        NgayDat = DateTime.Now,
                        TongTien = tongTien,
                        TrangThaiDonHang = "Chờ xác nhận",
                        GhiChu = ghiChu
                    };

                    _context.DonHangs.Add(donHang);
                    await _context.SaveChangesAsync();

                    foreach (var chiTiet in danhSachChiTietTam)
                    {
                        chiTiet.MaDonHang = donHang.MaDonHang;
                        _context.ChiTietDonHangs.Add(chiTiet);
                    }

                    _context.GioHang.RemoveRange(cartItems);
                    
                    await _context.SaveChangesAsync();
                    await transaction.CommitAsync();

                    return RedirectToAction("CheckOutSuccess", new { id = donHang.MaDonHang });
                }
                catch (Exception)
                {
                    await transaction.RollbackAsync();
                    TempData["ErrorMessage"] = "Đã xảy ra lỗi hệ thống trong quá trình thanh toán. Vui lòng thử lại!";
                    return RedirectToAction("Index", "Home");
                }
            }
        }

        // Customer: hủy đơn hàng trong vòng 30 phút sau khi đặt
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HuyDonHang(int id)
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName)) return RedirectToAction("Login", "TaiKhoan");

            var order = await _context.DonHangs.FindAsync(id);
            if (order == null || order.TenDangNhap != userName)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đơn hàng.";
                return RedirectToAction("LichSu");
            }

            if (order.TrangThaiDonHang != "Chờ xác nhận")
            {
                TempData["ErrorMessage"] = "Chỉ có thể hủy đơn hàng đang ở trạng thái \"Chờ xác nhận\".";
                return RedirectToAction("LichSu");
            }

            if (order.NgayDat.HasValue && DateTime.Now > order.NgayDat.Value.AddMinutes(30))
            {
                TempData["ErrorMessage"] = "Đã quá thời gian cho phép hủy (30 phút sau khi đặt hàng).";
                return RedirectToAction("LichSu");
            }

            order.TrangThaiDonHang = "Đã hủy";
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Đơn hàng #{id} đã được hủy thành công.";
            return RedirectToAction("LichSu");
        }

        // Action hiển thị trang xác nhận đặt hàng thành công
        public async Task<IActionResult> CheckOutSuccess(int id)
        {
            var donHang = await _context.DonHangs
                .AsNoTracking()
                .FirstOrDefaultAsync(d => d.MaDonHang == id);

            if (donHang == null)
            {
                return NotFound();
            }

            return View(donHang);
        }
    }
}