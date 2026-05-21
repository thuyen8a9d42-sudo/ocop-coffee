using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BaoCaoCuoiKy.Models;
using Microsoft.AspNetCore.Http; // Cần thiết để dùng Session

namespace BaoCaoCuoiKy.Controllers
{
    public class MonAnController : Controller
    {
        private readonly QuanLyNhaHangContext _context;

        public MonAnController(QuanLyNhaHangContext context)
        {
            _context = context;
        }

        // Hàm bổ trợ kiểm tra quyền Admin
        private bool IsAdmin()
        {
            var role = HttpContext.Session.GetString("UserRole");
            return role == "Admin";
        }

        // GET: MonAn/AdminIndex — trang quản trị danh sách món ăn
        public async Task<IActionResult> AdminIndex()
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");

            var monAns = await _context.MonAns
                .Include(m => m.MaLoaiNavigation)
                .OrderBy(m => m.MaLoai).ThenBy(m => m.TenMon)
                .ToListAsync();

            ViewBag.DanhSachLoai = await _context.LoaiMonAns.ToListAsync();
            return View(monAns);
        }

        // GET: MonAn hoặc MonAn?maLoai=L01
        public async Task<IActionResult> Index(string maLoai)
        {
            var query = _context.MonAns.Include(m => m.MaLoaiNavigation).AsQueryable();

            if (!string.IsNullOrEmpty(maLoai))
            {
                query = query.Where(m => m.MaLoai == maLoai);
                var loaiChon = await _context.LoaiMonAns.FindAsync(maLoai);
                ViewBag.TenLoaiChon = loaiChon?.TenLoai;
            }

            ViewBag.DanhSachLoai = await _context.LoaiMonAns.ToListAsync();
            var result = await query.ToListAsync();
            return View(result);
        }

        // GET: MonAn/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null) return NotFound();

            var monAn = await _context.MonAns
                .Include(m => m.MaLoaiNavigation)
                .FirstOrDefaultAsync(m => m.MaMon == id);

            if (monAn == null) return NotFound();

            // Lấy các bình luận đã được duyệt
            var reviews = await _context.DanhGia
                .Include(d => d.TenDangNhapNavigation)
                .Where(d => d.MaMon == id && d.TrangThaiDuyet == true)
                .OrderByDescending(d => d.NgayBinhLuan)
                .ToListAsync();

            ViewBag.DanhGia = reviews;
            ViewBag.AvgSao = reviews.Any() ? reviews.Average(d => d.SoSao ?? 0) : 0.0;

            var sessionUser = HttpContext.Session.GetString("UserName");
            if (!string.IsNullOrEmpty(sessionUser))
            {
                ViewBag.DaMuaMon = await _context.DonHangs
                    .Where(d => d.TenDangNhap == sessionUser &&
                           (d.TrangThaiDonHang == "Hoàn thành" || d.TrangThaiDonHang == "Đã xác nhận"))
                    .SelectMany(d => d.ChiTietDonHangs)
                    .AnyAsync(ct => ct.MaMon == id);

                ViewBag.DaRating = await _context.DanhGia
                    .AnyAsync(d => d.TenDangNhap == sessionUser && d.MaMon == id);
            }

            return View(monAn);
        }

        // GET: MonAn/Search
        public async Task<IActionResult> Search(string query)
        {
            if (string.IsNullOrEmpty(query))
            {
                return RedirectToAction("Index");
            }

            var ketQua = await _context.MonAns
                .Include(m => m.MaLoaiNavigation)
                .Where(m => m.TenMon.Contains(query))
                .ToListAsync();

            ViewBag.Query = query;
            ViewBag.DanhSachLoai = await _context.LoaiMonAns.ToListAsync();
            return View("Index", ketQua);
        }

        // ======================================================
        // CÁC CHỨC NĂNG CHỈ DÀNH CHO ADMIN
        // ======================================================

        // GET: MonAn/Create
        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToAction("AccessDenied", "Home");

            ViewData["MaLoai"] = new SelectList(_context.LoaiMonAns, "MaLoai", "TenLoai");
            return View();
        }

        // POST: MonAn/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaMon,MaLoai,TenMon,GiaBan,MoTaNgan,ChiTiet,HinhAnh,TrangThai,SoLuongTon")] MonAn monAn)
        {
            if (!IsAdmin()) return Forbid();

            ModelState.Remove("MaLoaiNavigation");

            if (await _context.MonAns.AnyAsync(m => m.MaMon == monAn.MaMon))
            {
                ModelState.AddModelError("MaMon", "Mã món này đã tồn tại.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    monAn.TrangThai ??= true;
                    monAn.SoLuongTon ??= 100;
                    _context.MonAns.Add(monAn);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Đã thêm món ăn \"{monAn.TenMon}\" thành công.";
                    return RedirectToAction(nameof(AdminIndex));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Lỗi khi lưu: {ex.InnerException?.Message ?? ex.Message}");
                }
            }
            ViewData["MaLoai"] = new SelectList(_context.LoaiMonAns, "MaLoai", "TenLoai", monAn.MaLoai);
            return View(monAn);
        }

        // GET: MonAn/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null) return NotFound();
            if (!IsAdmin()) return RedirectToAction("AccessDenied", "Home");

            var monAn = await _context.MonAns.FindAsync(id);
            if (monAn == null) return NotFound();
            
            ViewData["MaLoai"] = new SelectList(_context.LoaiMonAns, "MaLoai", "TenLoai", monAn.MaLoai);
            return View(monAn);
        }

        // POST: MonAn/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("MaMon,MaLoai,TenMon,GiaBan,MoTaNgan,ChiTiet,HinhAnh,TrangThai,SoLuongTon")] MonAn monAn)
        {
            if (id != monAn.MaMon) return NotFound();
            if (!IsAdmin()) return Forbid();

            ModelState.Remove("MaLoaiNavigation");

            if (ModelState.IsValid)
            {
                // Load entity đang được theo dõi, chỉ cập nhật scalar — tránh navigation property conflicts
                var existing = await _context.MonAns.FindAsync(id);
                if (existing == null) return NotFound();

                existing.MaLoai     = monAn.MaLoai;
                existing.TenMon     = monAn.TenMon;
                existing.GiaBan     = monAn.GiaBan;
                existing.MoTaNgan   = monAn.MoTaNgan;
                existing.ChiTiet    = monAn.ChiTiet;
                existing.HinhAnh    = monAn.HinhAnh;
                existing.TrangThai  = monAn.TrangThai;
                existing.SoLuongTon = monAn.SoLuongTon;

                try
                {
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Đã cập nhật món \"{existing.TenMon}\" thành công.";
                    return RedirectToAction(nameof(AdminIndex));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Lỗi khi lưu: {ex.InnerException?.Message ?? ex.Message}");
                }
            }
            ViewData["MaLoai"] = new SelectList(_context.LoaiMonAns, "MaLoai", "TenLoai", monAn.MaLoai);
            return View(monAn);
        }

        // GET: MonAn/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null) return NotFound();
            if (!IsAdmin()) return RedirectToAction("AccessDenied", "Home");

            var monAn = await _context.MonAns
                .Include(m => m.MaLoaiNavigation)
                .FirstOrDefaultAsync(m => m.MaMon == id);
            
            if (monAn == null) return NotFound();

            return View(monAn);
        }

        // POST: MonAn/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            if (!IsAdmin()) return Forbid();

            var monAn = await _context.MonAns.FindAsync(id);
            if (monAn != null)
            {
                // Xóa các bản ghi phụ thuộc trước để tránh lỗi khóa ngoại
                var gioHang = await _context.GioHang.Where(g => g.MaMon == id).ToListAsync();
                if (gioHang.Any()) _context.GioHang.RemoveRange(gioHang);

                var danhGia = await _context.DanhGia.Where(d => d.MaMon == id).ToListAsync();
                if (danhGia.Any()) _context.DanhGia.RemoveRange(danhGia);

                var chiTiet = await _context.ChiTietDonHangs.Where(c => c.MaMon == id).ToListAsync();
                if (chiTiet.Any()) _context.ChiTietDonHangs.RemoveRange(chiTiet);

                _context.MonAns.Remove(monAn);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Đã xóa món ăn \"{monAn.TenMon}\" thành công.";
            }

            return RedirectToAction(nameof(AdminIndex));
        }

        private bool MonAnExists(string id)
        {
            return _context.MonAns.Any(e => e.MaMon == id);
        }
    }
}