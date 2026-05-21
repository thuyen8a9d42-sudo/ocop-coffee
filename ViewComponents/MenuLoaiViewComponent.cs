using BaoCaoCuoiKy.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BaoCaoCuoiKy.ViewComponents
{
    public class MenuLoaiViewComponent : ViewComponent
    {
        private readonly QuanLyNhaHangContext _context;

        public MenuLoaiViewComponent(QuanLyNhaHangContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Lấy danh sách loại món ăn để hiện lên Menu
            var loaiMonAns = await _context.LoaiMonAns
                .OrderBy(x => x.TenLoai)
                .ToListAsync();
                
            return View(loaiMonAns); // Trả về Default.cshtml ở Bước 2
        }
    }
}