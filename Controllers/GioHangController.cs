using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BaoCaoCuoiKy.Models;
using Microsoft.AspNetCore.Http; // Thư viện để dùng Session

namespace BaoCaoCuoiKy.Controllers
{
    public class GioHangController : Controller
    {
        private readonly QuanLyNhaHangContext _context;

        public GioHangController(QuanLyNhaHangContext context)
        {
            _context = context;
        }

        // ==========================================
        // HÀM QUAN TRỌNG NHẤT: Xử lý khi nhấn nút ĐẶT MÓN
        // ==========================================
        [HttpPost]
        public async Task<IActionResult> AddToCart(string maMon, int soLuong)
        {
            // 1. Lấy UserName từ Session
            var userName = HttpContext.Session.GetString("UserName");

            if (string.IsNullOrEmpty(userName))
            {
                // Nếu chưa đăng nhập, chuyển hướng sang trang Login của TaiKhoan
                return RedirectToAction("Login", "TaiKhoan");
            }

            // 2. Kiểm tra xem món này đã có trong giỏ hàng của người dùng này chưa
            // Lưu ý: Kiểm tra kỹ tên DbSet trong Context của bạn là .GioHang hay .GioHangs
            var cartItem = await _context.GioHang
                .FirstOrDefaultAsync(g => g.TenDangNhap == userName && g.MaMon == maMon);

            if (cartItem != null)
            {
                // Nếu đã có: Cộng dồn số lượng
                cartItem.SoLuong += soLuong;
                _context.Update(cartItem);
            }
            else
            {
                // Nếu chưa có: Tạo mới
                var newItem = new GioHang
                {
                    TenDangNhap = userName,
                    MaMon = maMon,
                    SoLuong = soLuong,
                    NgayThem = DateTime.Now
                };
                _context.Add(newItem);
            }

            // 3. Lưu vào Database và chuyển về trang danh sách giỏ hàng
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: GioHang - Chỉ hiển thị giỏ hàng của người đang đăng nhập
        public async Task<IActionResult> Index()
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToAction("Login", "TaiKhoan");
            }

            var items = _context.GioHang
                .Include(g => g.MaMonNavigation)
                .Include(g => g.TaiKhoan)
                .Where(g => g.TenDangNhap == userName); // Lọc theo người dùng

            return View(await items.ToListAsync());
        }

        // GET: GioHang/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var gioHang = await _context.GioHang
                .Include(g => g.MaMonNavigation)
                .Include(g => g.TaiKhoan)
                .FirstOrDefaultAsync(m => m.MaGioHang == id);

            if (gioHang == null) return NotFound();

            return View(gioHang);
        }

        // GET: GioHang/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var gioHang = await _context.GioHang.FindAsync(id);
            if (gioHang == null) return NotFound();

            ViewData["MaMon"] = new SelectList(_context.MonAns, "MaMon", "TenMon", gioHang.MaMon);
            return View(gioHang);
        }

        // POST: GioHang/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaGioHang,TenDangNhap,MaMon,SoLuong,NgayThem")] GioHang gioHang)
        {
            if (id != gioHang.MaGioHang) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(gioHang);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!GioHangExists(gioHang.MaGioHang)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(gioHang);
        }

        // POST: GioHang/UpdateQuantity
        // Dùng cho việc cập nhật số lượng trực tiếp từ trang giỏ hàng
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateQuantity(int maGioHang, int soLuong)
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToAction("Login", "TaiKhoan");
            }

            var gioHangItem = await _context.GioHang
                .FirstOrDefaultAsync(g => g.MaGioHang == maGioHang && g.TenDangNhap == userName);

            if (gioHangItem == null)
            {
                return NotFound();
            }

            if (soLuong <= 0)
            {
                _context.GioHang.Remove(gioHangItem); // Xóa nếu số lượng về 0
            }
            else
            {
                gioHangItem.SoLuong = soLuong;
                _context.Update(gioHangItem);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: GioHang/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var gioHang = await _context.GioHang
                .Include(g => g.MaMonNavigation)
                .Include(g => g.TaiKhoan)
                .FirstOrDefaultAsync(m => m.MaGioHang == id);

            if (gioHang == null) return NotFound();

            return View(gioHang);
        }

        // POST: GioHang/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var gioHang = await _context.GioHang.FindAsync(id);
            if (gioHang != null)
            {
                _context.GioHang.Remove(gioHang);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool GioHangExists(int id)
        {
            return _context.GioHang.Any(e => e.MaGioHang == id);
        }
    }
}
