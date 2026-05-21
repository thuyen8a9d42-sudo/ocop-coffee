using System;
using System.Collections.Generic;

namespace BaoCaoCuoiKy.Models;

public partial class ChiTietDonHang
{
    public int MaDonHang { get; set; }

    public string MaMon { get; set; } = null!;

    public int SoLuong { get; set; }

    public decimal? GiaTaiThoiDiem { get; set; }

    public virtual DonHang MaDonHangNavigation { get; set; } = null!;

    public virtual MonAn MaMonNavigation { get; set; } = null!;
}
