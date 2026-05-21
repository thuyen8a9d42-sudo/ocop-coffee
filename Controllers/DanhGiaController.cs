using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BaoCaoCuoiKy.Models;

namespace BaoCaoCuoiKy.Controllers
{
    public class DanhGiaController : Controller
    {
        private readonly QuanLyNhaHangContext _context;

        public DanhGiaController(QuanLyNhaHangContext context)
        {
            _context = context;
        }

        private bool IsAdmin() => HttpContext.Session.GetString("UserRole") == "Admin";

        // Customer: gửi bình luận (chỉ khi đã mua và chưa đánh giá)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PostComment(string maMon, int soSao, string noiDung, string? returnUrl = null)
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName)) return RedirectToAction("Login", "TaiKhoan");

            // Kiểm tra đã mua món này và đơn hàng hoàn thành
            var daMua = await _context.DonHangs
                .Where(d => d.TenDangNhap == userName &&
                       (d.TrangThaiDonHang == "Hoàn thành" || d.TrangThaiDonHang == "Đã xác nhận"))
                .SelectMany(d => d.ChiTietDonHangs)
                .AnyAsync(ct => ct.MaMon == maMon);

            if (!daMua)
            {
                TempData["ErrorMessage"] = "Bạn chỉ có thể đánh giá món ăn đã mua và hoàn thành đơn hàng.";
                return RedirectLocal(returnUrl) ?? RedirectToAction("Details", "MonAn", new { id = maMon });
            }

            // Kiểm tra đã đánh giá chưa
            var daDanhGia = await _context.DanhGia.AnyAsync(d => d.TenDangNhap == userName && d.MaMon == maMon);
            if (daDanhGia)
            {
                TempData["ErrorMessage"] = "Bạn đã đánh giá món ăn này rồi.";
                return RedirectLocal(returnUrl) ?? RedirectToAction("Details", "MonAn", new { id = maMon });
            }

            if (!string.IsNullOrWhiteSpace(noiDung))
            {
                var dg = new DanhGium
                {
                    MaMon = maMon,
                    TenDangNhap = userName,
                    NoiDung = noiDung.Trim(),
                    SoSao = soSao,
                    NgayBinhLuan = DateTime.Now,
                    TrangThaiDuyet = false
                };
                _context.DanhGia.Add(dg);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Cảm ơn bạn đã đánh giá! Bình luận đang chờ kiểm duyệt.";
            }

            return RedirectLocal(returnUrl) ?? RedirectToAction("Details", "MonAn", new { id = maMon });
        }

        private IActionResult? RedirectLocal(string? url)
        {
            if (!string.IsNullOrEmpty(url) && Url.IsLocalUrl(url))
                return Redirect(url);
            return null;
        }

        public async Task<IActionResult> AdminIndex(string? trangThai, string? maMon)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");

            var query = _context.DanhGia
                .Include(d => d.MaMonNavigation)
                .Include(d => d.TenDangNhapNavigation)
                .AsQueryable();

            if (trangThai == "chua") query = query.Where(d => d.TrangThaiDuyet != true);
            else if (trangThai == "duyet") query = query.Where(d => d.TrangThaiDuyet == true);

            if (!string.IsNullOrEmpty(maMon)) query = query.Where(d => d.MaMon == maMon);

            var list = await query.OrderByDescending(d => d.NgayBinhLuan).ToListAsync();

            ViewBag.TrangThai = trangThai;
            ViewBag.MaMonFilter = maMon;
            ViewBag.TotalCount = await _context.DanhGia.CountAsync();
            ViewBag.DuyetCount = await _context.DanhGia.CountAsync(d => d.TrangThaiDuyet == true);
            ViewBag.ChuaDuyetCount = await _context.DanhGia.CountAsync(d => d.TrangThaiDuyet != true);
            ViewBag.DanhSachMon = await _context.MonAns.OrderBy(m => m.TenMon).ToListAsync();

            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Duyet(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");

            var dg = await _context.DanhGia.FindAsync(id);
            if (dg != null)
            {
                dg.TrangThaiDuyet = true;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã duyệt đánh giá.";
            }
            return RedirectToAction(nameof(AdminIndex));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HuyDuyet(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");

            var dg = await _context.DanhGia.FindAsync(id);
            if (dg != null)
            {
                dg.TrangThaiDuyet = false;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã hủy duyệt đánh giá.";
            }
            return RedirectToAction(nameof(AdminIndex));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");

            var dg = await _context.DanhGia.FindAsync(id);
            if (dg != null)
            {
                _context.DanhGia.Remove(dg);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Đã xóa đánh giá.";
            }
            return RedirectToAction(nameof(AdminIndex));
        }
    }
}
