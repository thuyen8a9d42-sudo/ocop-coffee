using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using BaoCaoCuoiKy.Models;
using Microsoft.EntityFrameworkCore;

namespace BaoCaoCuoiKy.Controllers
{
    public class HomeController : Controller
    {
        private readonly QuanLyNhaHangContext _context;

        public HomeController(QuanLyNhaHangContext context)
        {
            _context = context;
        }

        // Trang chủ: Hiển thị danh sách món ăn
        public async Task<IActionResult> Index()
        {
            // Truy vấn danh sách món ăn đang hoạt động từ DB
            var danhSachMonAn = await _context.MonAns
                .Where(m => m.TrangThai == true)
                .Include(m => m.MaLoaiNavigation)
                .ToListAsync();

            // Trả về View cùng với danh sách món ăn (Model)
            return View(danhSachMonAn);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [HttpGet]
        public IActionResult LienHe()
        {
            return View(new LienHe());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LienHe(LienHe model)
        {
            if (ModelState.IsValid)
            {
                model.NgayGui = DateTime.Now;
                _context.LienHes.Add(model);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "✅ Cảm ơn bạn đã liên hệ! Chúng tôi sẽ phản hồi trong thời gian sớm nhất.";
                return RedirectToAction("LienHe");
            }
            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}