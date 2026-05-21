using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BaoCaoCuoiKy.Models;

namespace BaoCaoCuoiKy.Controllers_Admin
{
    public class DanhGiumController : Controller
    {
        private readonly QuanLyNhaHangContext _context;

        public DanhGiumController(QuanLyNhaHangContext context)
        {
            _context = context;
        }

        // GET: DanhGium
        public async Task<IActionResult> Index()
        {
            var quanLyNhaHangContext = _context.DanhGia.Include(d => d.MaMonNavigation).Include(d => d.TenDangNhapNavigation);
            return View(await quanLyNhaHangContext.ToListAsync());
        }

        // GET: DanhGium/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var danhGium = await _context.DanhGia
                .Include(d => d.MaMonNavigation)
                .Include(d => d.TenDangNhapNavigation)
                .FirstOrDefaultAsync(m => m.MaDg == id);
            
            if (danhGium == null) return NotFound();

            return View(danhGium);
        }

        // --- GỘP LOGIC LỌC TỪ KHÓA VÀO ĐÂY ---
        // POST: DanhGium/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaDg,MaMon,TenDangNhap,NoiDung,SoSao,NgayBinhLuan,TrangThaiDuyet")] DanhGium danhGium)
        {
            if (ModelState.IsValid)
            {
                // 1. Thực hiện lọc từ khóa nhạy cảm trước khi lưu
                if (!string.IsNullOrEmpty(danhGium.NoiDung))
                {
                    string[] badWords = { "từ_xấu_1", "từ_xấu_2", "lừa_đảo", "xấu", "tệ" };
                    foreach (var word in badWords)
                    {
                        if (danhGium.NoiDung.Contains(word, StringComparison.OrdinalIgnoreCase))
                        {
                            danhGium.NoiDung = danhGium.NoiDung.Replace(word, "***");
                        }
                    }
                }

                // 2. Thiết lập các thông tin mặc định nếu thiếu
                danhGium.NgayBinhLuan = DateTime.Now;
                danhGium.TrangThaiDuyet = false; // Mặc định chờ duyệt

                _context.Add(danhGium);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            
            ViewData["MaMon"] = new SelectList(_context.MonAns, "MaMon", "TenMon", danhGium.MaMon);
            ViewData["TenDangNhap"] = new SelectList(_context.TaiKhoans, "TenDangNhap", "HoTen", danhGium.TenDangNhap);
            return View(danhGium);
        }

        // GET: DanhGium/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var danhGium = await _context.DanhGia.FindAsync(id);
            if (danhGium == null) return NotFound();

            ViewData["MaMon"] = new SelectList(_context.MonAns, "MaMon", "TenMon", danhGium.MaMon);
            ViewData["TenDangNhap"] = new SelectList(_context.TaiKhoans, "TenDangNhap", "HoTen", danhGium.TenDangNhap);
            return View(danhGium);
        }

        // POST: DanhGium/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaDg,MaMon,TenDangNhap,NoiDung,SoSao,NgayBinhLuan,TrangThaiDuyet")] DanhGium danhGium)
        {
            if (id != danhGium.MaDg) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Lọc lại từ khóa khi Admin sửa nội dung nếu cần
                    if (!string.IsNullOrEmpty(danhGium.NoiDung))
                    {
                        string[] badWords = { "từ_xấu_1", "từ_xấu_2", "lừa_đảo" };
                        foreach (var word in badWords)
                        {
                            danhGium.NoiDung = danhGium.NoiDung.Replace(word, "***");
                        }
                    }

                    _context.Update(danhGium);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DanhGiumExists(danhGium.MaDg)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(danhGium);
        }

        // GET: DanhGium/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var danhGium = await _context.DanhGia
                .Include(d => d.MaMonNavigation)
                .Include(d => d.TenDangNhapNavigation)
                .FirstOrDefaultAsync(m => m.MaDg == id);

            if (danhGium == null) return NotFound();

            return View(danhGium);
        }

        // POST: DanhGium/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var danhGium = await _context.DanhGia.FindAsync(id);
            if (danhGium != null)
            {
                _context.DanhGia.Remove(danhGium);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DanhGiumExists(int id)
        {
            return _context.DanhGia.Any(e => e.MaDg == id);
        }
    }
}