using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BaoCaoCuoiKy.Models;

public partial class TaiKhoan
{
    // --- THÔNG TIN ĐĂNG NHẬP ---
    [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
    [Display(Name = "Tên đăng nhập")]
    public string TenDangNhap { get; set; } = null!;

    [Required(ErrorMessage = "Mật khẩu là bắt buộc")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Mật khẩu phải từ 8 ký tự trở lên")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$", 
        ErrorMessage = "Mật khẩu phải có chữ hoa, chữ thường, số và ký tự đặc biệt")]
    [Display(Name = "Mật khẩu")]
    [DataType(DataType.Password)]
    public string MatKhauHash { get; set; } = null!;

    [NotMapped] // Thuộc tính này chỉ dùng để kiểm tra trên Form, không tạo cột trong CSDL
    [DataType(DataType.Password)]
    [Display(Name = "Xác nhận mật khẩu")]
    [Compare("MatKhauHash", ErrorMessage = "Mật khẩu xác nhận không khớp.")]
    public string? ConfirmPassword { get; set; }

    // --- THÔNG TIN CÁ NHÂN ---
    [Required(ErrorMessage = "Họ tên không được để trống")]
    [Display(Name = "Họ và tên")]
    public string HoTen { get; set; } = null!;

    [Required(ErrorMessage = "Email không được để trống")]
    [EmailAddress(ErrorMessage = "Địa chỉ Email không hợp lệ")]
    [Display(Name = "Email")]
    public string Email { get; set; } = null!;

    [Display(Name = "Số điện thoại")]
    [RegularExpression(@"^0\d{9}$", ErrorMessage = "Số điện thoại phải bắt đầu bằng số 0 và có 10 chữ số")]
    public string? SoDienThoai { get; set; }

    // --- THÔNG TIN HỆ THỐNG ---
    [Display(Name = "Vai trò")]
    public string? VaiTro { get; set; }

    public string? Otp { get; set; }

    [Display(Name = "Đã xác minh")]
    public bool? IsVerified { get; set; }

    [Display(Name = "Ngày tạo")]
    public DateTime? NgayTao { get; set; }

    [Display(Name = "Trạng thái")]
    public bool? TrangThai { get; set; }

    // --- QUAN HỆ DỮ LIỆU (NAVIGATION PROPERTIES) ---
    public virtual ICollection<DanhGium> DanhGia { get; set; } = new List<DanhGium>();
    public virtual ICollection<DonHang> DonHangs { get; set; } = new List<DonHang>();
}