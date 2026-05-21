using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaoCaoCuoiKy.Models
{
    [Table("GioHang")]
    public partial class GioHang
    {
        [Key]
        public int MaGioHang { get; set; }

        [Required]
        [StringLength(50)]
        public string TenDangNhap { get; set; }

        [Required]
        [StringLength(20)]
        public string MaMon { get; set; }

        public int SoLuong { get; set; }

        public DateTime? NgayThem { get; set; }

        // Liên kết dữ liệu (Navigation Properties)
        [ForeignKey("MaMon")]
  public virtual MonAn MaMonNavigation { get; set; } 
// Hoặc có thể là:
// public virtual MonAn MonAn { get; set; }

        [ForeignKey("TenDangNhap")]
        public virtual TaiKhoan TaiKhoan { get; set; }
    }
}
