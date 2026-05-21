using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BaoCaoCuoiKy.Models;
using Microsoft.AspNetCore.Authorization;

namespace BaoCaoCuoiKy.Controllers_Admin
{
    public class LienHeController : Controller
    {
        private readonly QuanLyNhaHangContext _context;

        public LienHeController(QuanLyNhaHangContext context)
        {
            _context = context;
        }

        // ==========================================
        // DÀNH CHO KHÁCH HÀNG (PUBLIC)
        // ==========================================

        // GET: LienHe/GuiLienHe (Trang để khách nhập form)
        [AllowAnonymous]
        public IActionResult GuiLienHe()
        {
            return View();
        }

        // POST: LienHe/GuiLienHe
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuiLienHe([Bind("HoTen,Email,TieuDe,NoiDung")] LienHe model)
        {
            if (ModelState.IsValid)
            {
                model.NgayGui = DateTime.Now;
                _context.LienHes.Add(model);
                await _context.SaveChangesAsync();
                
                // Sử dụng TempData để hiển thị thông báo thành công ở View
                TempData["Success"] = "Cảm ơn bạn đã phản hồi, chúng tôi sẽ liên hệ sớm!";
                return RedirectToAction("Index", "Home");
            }
            return View(model);
        }

        // ==========================================
        // DÀNH CHO QUẢN TRỊ VIÊN (ADMIN)
        // ==========================================

        // GET: LienHe
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            return View(await _context.LienHes.OrderByDescending(x => x.NgayGui).ToListAsync());
        }

        // GET: LienHe/Details/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var lienHe = await _context.LienHes
                .FirstOrDefaultAsync(m => m.MaLienHe == id);
            
            if (lienHe == null) return NotFound();

            return View(lienHe);
        }

        // GET: LienHe/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var lienHe = await _context.LienHes.FindAsync(id);
            if (lienHe == null) return NotFound();
            
            return View(lienHe);
        }

        // POST: LienHe/Edit/5
        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaLienHe,HoTen,Email,TieuDe,NoiDung,NgayGui")] LienHe lienHe)
        {
            if (id != lienHe.MaLienHe) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(lienHe);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LienHeExists(lienHe.MaLienHe)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(lienHe);
        }

        // GET: LienHe/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var lienHe = await _context.LienHes
                .FirstOrDefaultAsync(m => m.MaLienHe == id);
            
            if (lienHe == null) return NotFound();

            return View(lienHe);
        }

        // POST: LienHe/Delete/5
        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var lienHe = await _context.LienHes.FindAsync(id);
            if (lienHe != null)
            {
                _context.LienHes.Remove(lienHe);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LienHeExists(int id)
        {
            return _context.LienHes.Any(e => e.MaLienHe == id);
        }
    }
}