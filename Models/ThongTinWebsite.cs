using System;
using System.Collections.Generic;

namespace BaoCaoCuoiKy.Models;

public partial class ThongTinWebsite
{
    public int Id { get; set; }

    public string? TenNhaHang { get; set; }

    public string? DiaChi { get; set; }

    public string? Hotline { get; set; }

    public string? EmailLienHe { get; set; }

    public string? GoogleMapHtml { get; set; }

    public string? BaiVietGioiThieu { get; set; }

    public string? Logo { get; set; }
}
