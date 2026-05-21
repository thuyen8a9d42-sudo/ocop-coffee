using System;
using System.Collections.Generic;

namespace BaoCaoCuoiKy.Models;

public partial class LoaiMonAn
{
    public string MaLoai { get; set; } = null!;

    public string TenLoai { get; set; } = null!;

    public string? MaLoaiCha { get; set; }

    public string? MoTa { get; set; }

    public virtual ICollection<LoaiMonAn> InverseMaLoaiChaNavigation { get; set; } = new List<LoaiMonAn>();

    public virtual LoaiMonAn? MaLoaiChaNavigation { get; set; }

    public virtual ICollection<MonAn> MonAns { get; set; } = new List<MonAn>();
}
