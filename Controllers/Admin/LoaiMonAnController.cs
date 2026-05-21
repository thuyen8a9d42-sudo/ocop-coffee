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
    public class LoaiMonAnController : Controller
    {
        private readonly QuanLyNhaHangContext _context;

        public LoaiMonAnController(QuanLyNhaHangContext context)
        {
            _context = context;
        }

        // GET: LoaiMonAn
        public async Task<IActionResult> Index()
        {
            var quanLyNhaHangContext = _context.LoaiMonAns.Include(l => l.MaLoaiChaNavigation);
            return View(await quanLyNhaHangContext.ToListAsync());
        }

        // GET: LoaiMonAn/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaiMonAn = await _context.LoaiMonAns
                .Include(l => l.MaLoaiChaNavigation)
                .FirstOrDefaultAsync(m => m.MaLoai == id);
            if (loaiMonAn == null)
            {
                return NotFound();
            }

            return View(loaiMonAn);
        }

        // GET: LoaiMonAn/Create
        public IActionResult Create()
        {
            ViewData["MaLoaiCha"] = new SelectList(_context.LoaiMonAns, "MaLoai", "MaLoai");
            return View();
        }

        // POST: LoaiMonAn/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaLoai,TenLoai,MaLoaiCha,MoTa")] LoaiMonAn loaiMonAn)
        {
            if (ModelState.IsValid)
            {
                _context.Add(loaiMonAn);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaLoaiCha"] = new SelectList(_context.LoaiMonAns, "MaLoai", "MaLoai", loaiMonAn.MaLoaiCha);
            return View(loaiMonAn);
        }

        // GET: LoaiMonAn/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaiMonAn = await _context.LoaiMonAns.FindAsync(id);
            if (loaiMonAn == null)
            {
                return NotFound();
            }
            ViewData["MaLoaiCha"] = new SelectList(_context.LoaiMonAns, "MaLoai", "MaLoai", loaiMonAn.MaLoaiCha);
            return View(loaiMonAn);
        }

        // POST: LoaiMonAn/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("MaLoai,TenLoai,MaLoaiCha,MoTa")] LoaiMonAn loaiMonAn)
        {
            if (id != loaiMonAn.MaLoai)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(loaiMonAn);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LoaiMonAnExists(loaiMonAn.MaLoai))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["MaLoaiCha"] = new SelectList(_context.LoaiMonAns, "MaLoai", "MaLoai", loaiMonAn.MaLoaiCha);
            return View(loaiMonAn);
        }

        // GET: LoaiMonAn/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var loaiMonAn = await _context.LoaiMonAns
                .Include(l => l.MaLoaiChaNavigation)
                .FirstOrDefaultAsync(m => m.MaLoai == id);
            if (loaiMonAn == null)
            {
                return NotFound();
            }

            return View(loaiMonAn);
        }

        // POST: LoaiMonAn/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var loaiMonAn = await _context.LoaiMonAns.FindAsync(id);
            if (loaiMonAn != null)
            {
                _context.LoaiMonAns.Remove(loaiMonAn);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LoaiMonAnExists(string id)
        {
            return _context.LoaiMonAns.Any(e => e.MaLoai == id);
        }
    }
}
