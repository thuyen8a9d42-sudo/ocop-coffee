using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BaoCaoCuoiKy.Models;

namespace BaoCaoCuoiKy.Controllers
{
    public class LienHeController : Controller
    {
        private readonly QuanLyNhaHangContext _context;

        public LienHeController(QuanLyNhaHangContext context)
        {
            _context = context;
        }

        private bool IsAdmin() => HttpContext.Session.GetString("UserRole") == "Admin";

        public async Task<IActionResult> AdminIndex(string? search)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");

            var query = _context.LienHes.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(l => (l.HoTen != null && l.HoTen.Contains(search))
                                      || (l.Email != null && l.Email.Contains(search))
                                      || (l.TieuDe != null && l.TieuDe.Contains(search)));

            var list = await query.OrderByDescending(l => l.NgayGui).ToListAsync();

            ViewBag.Search = search;
            ViewBag.TotalCount = await _context.LienHes.CountAsync();

            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Xoa(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");

            var lh = await _context.LienHes.FindAsync(id);
            if (lh != null)
            {
                _context.LienHes.Remove(lh);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã xóa tin nhắn từ {lh.HoTen}.";
            }
            return RedirectToAction(nameof(AdminIndex));
        }
    }
}
