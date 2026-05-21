using System;
using System.Collections.Generic;

namespace BaoCaoCuoiKy.Models;

public partial class MonAn
{
    public string MaMon { get; set; } = null!;

    public string MaLoai { get; set; } = null!;

    public string TenMon { get; set; } = null!;

    public decimal GiaBan { get; set; }

    public string? MoTaNgan { get; set; }

    public string? ChiTiet { get; set; }

    public string? HinhAnh { get; set; }

    public bool? TrangThai { get; set; }

    public int? SoLuongTon { get; set; }

    public virtual ICollection<ChiTietDonHang> ChiTietDonHangs { get; set; } = new List<ChiTietDonHang>();

    public virtual ICollection<DanhGium> DanhGia { get; set; } = new List<DanhGium>();

    public virtual LoaiMonAn MaLoaiNavigation { get; set; } = null!;
}
