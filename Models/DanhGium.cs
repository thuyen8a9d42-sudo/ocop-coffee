using System;
using System.Collections.Generic;

namespace BaoCaoCuoiKy.Models;

public partial class DanhGium
{
    public int MaDg { get; set; }

    public string MaMon { get; set; } = null!;

    public string TenDangNhap { get; set; } = null!;

    public string NoiDung { get; set; } = null!;

    public int? SoSao { get; set; }

    public DateTime? NgayBinhLuan { get; set; }

    public bool? TrangThaiDuyet { get; set; }

    public virtual MonAn MaMonNavigation { get; set; } = null!;

    public virtual TaiKhoan TenDangNhapNavigation { get; set; } = null!;
}
