using System;
using System.Collections.Generic;

namespace BaoCaoCuoiKy.Models;

public partial class DonHang
{
    public int MaDonHang { get; set; }

    public string TenDangNhap { get; set; } = null!;

    public DateTime? NgayDat { get; set; }

    public decimal? TongTien { get; set; }

    public string? TrangThaiDonHang { get; set; }

    public string? GhiChu { get; set; }

    public string? MaQrThanhToan { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual TaiKhoan TenDangNhapNavigation { get; set; } = null!;
}
