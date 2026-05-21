using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using BaoCaoCuoiKy.Models;
using BaoCaoCuoiKy.Services;

namespace BaoCaoCuoiKy.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly QuanLyNhaHangContext _context;
        private readonly IEmailSender _emailSender;

        public TaiKhoanController(QuanLyNhaHangContext context, IEmailSender emailSender)
        {
            _context = context;
            _emailSender = emailSender;
        }

        // ==========================================
        // 1. AUTHENTICATION (ĐĂNG NHẬP/ĐĂNG KÝ)
        // ==========================================

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(TaiKhoan model)
        {
            if (ModelState.IsValid)
            {
                // --- 1. Kiểm tra trùng lặp Email trước khi lưu ---
                var emailQuatru = model.Email.Trim().ToLower();
                bool isEmailExist = await _context.TaiKhoans.AnyAsync(t => t.Email.ToLower() == emailQuatru);

                if (isEmailExist)
                {
                    ModelState.AddModelError("Email", "Email này đã được đăng ký hệ thống rồi. Vui lòng sử dụng email khác hoặc chọn Quên mật khẩu.");
                    return View(model);
                }

                // --- 2. Kiểm tra trùng lặp Tên đăng nhập ---
                if (await _context.TaiKhoans.AnyAsync(u => u.TenDangNhap == model.TenDangNhap))
                {
                    ModelState.AddModelError("TenDangNhap", "Tên đăng nhập này đã có người dùng.");
                    return View(model);
                }

                model.MatKhauHash = PasswordHasher.Hash(model.MatKhauHash);
                model.NgayTao = DateTime.Now;
                model.VaiTro = "Customer";
                model.TrangThai = true;
                model.IsVerified = false;
                model.Otp = new Random().Next(100000, 999999).ToString();

                _context.Add(model);
                await _context.SaveChangesAsync();

                // Gửi mail thông báo OTP
                await _emailSender.SendEmailAsync(model.Email, "Mã xác thực OTP", $"Mã OTP của bạn là: <b style='font-size:24px;letter-spacing:4px'>{model.Otp}</b>");

                return RedirectToAction("VerifyOtp", new { tenDangNhap = model.TenDangNhap });
            }
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> VerifyOtp(string tenDangNhap)
        {
            if (string.IsNullOrEmpty(tenDangNhap)) return RedirectToAction("Register");
            ViewBag.TenDangNhap = tenDangNhap;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyOtp(string tenDangNhap, string otp)
        {
            var user = await _context.TaiKhoans.FirstOrDefaultAsync(u => u.TenDangNhap == tenDangNhap);
            if (user == null) return NotFound();

            // Kiểm tra thời hạn 60 giây (dựa trên NgayTao)
            if (user.NgayTao.HasValue && DateTime.Now > user.NgayTao.Value.AddSeconds(60))
            {
                TempData["ErrorMessage"] = "Mã OTP đã hết hạn (quá 60s). Vui lòng gửi lại mã.";
                return RedirectToAction("VerifyOtp", new { tenDangNhap });
            }

            if (user.Otp == otp)
            {
                user.IsVerified = true;
                user.Otp = null;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Xác thực thành công! Mời bạn đăng nhập.";
                return RedirectToAction("Login");
            }

            TempData["ErrorMessage"] = "Mã OTP không chính xác.";
            return RedirectToAction("VerifyOtp", new { tenDangNhap });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResendOtp(string tenDangNhap)
        {
            var user = await _context.TaiKhoans.FirstOrDefaultAsync(u => u.TenDangNhap == tenDangNhap);
            if (user != null)
            {
                user.Otp = new Random().Next(100000, 999999).ToString();
                user.NgayTao = DateTime.Now; // Reset lại thời gian để tính 60s mới
                await _context.SaveChangesAsync();
                await _emailSender.SendEmailAsync(user.Email, "Mã OTP mới", $"Mã OTP mới của bạn là: {user.Otp}");
                TempData["Message"] = "Mã OTP mới đã được gửi.";
            }
            return RedirectToAction("VerifyOtp", new { tenDangNhap });
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string tenDangNhap, string matKhau)
        {
            var hashedInput = PasswordHasher.Hash(matKhau);
            var user = await _context.TaiKhoans
                .FirstOrDefaultAsync(u => u.TenDangNhap == tenDangNhap && u.MatKhauHash == hashedInput);

            if (user != null)
            {
                if (user.TrangThai == false)
                {
                    ViewBag.Error = "Tài khoản của bạn đã bị khóa!";
                    return View();
                }

                // Lưu thông tin vào Session
                HttpContext.Session.SetString("UserName", user.TenDangNhap);
                HttpContext.Session.SetString("UserTen", user.HoTen);
                HttpContext.Session.SetString("UserRole", user.VaiTro ?? "Customer");

                // ĐIỀU HƯỚNG DỰA TRÊN VAI TRÒ
                if (user.VaiTro == "Admin")
                {
                    return RedirectToAction("Dashboard"); // Admin vào thẳng Dashboard
                }
                
                return RedirectToAction("Index", "Home"); // Khách hàng vào trang chủ
            }

            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không chính xác!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // ==========================================
        // 2. ADMIN DASHBOARD (TRANG CHỦ QUẢN TRỊ)
        // ==========================================

        public async Task<IActionResult> Dashboard()
        {
            // Kiểm tra quyền Admin
            if (HttpContext.Session.GetString("UserRole") != "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            // Thống kê dữ liệu cho các Card
            ViewBag.TotalUsers = await _context.TaiKhoans.CountAsync();
            ViewBag.TotalOrders = await _context.DonHangs.CountAsync();
            ViewBag.TotalRevenue = await _context.DonHangs.SumAsync(d => d.TongTien ?? 0);
            ViewBag.NewOrders = await _context.DonHangs.CountAsync(d => d.TrangThaiDonHang == "Chờ xác nhận");

            // Lấy 5 đơn hàng mới nhất hiển thị ở bảng bên phải
            var recentOrders = await _context.DonHangs
                .Include(d => d.ChiTietDonHangs)
                    .ThenInclude(ct => ct.MaMonNavigation)
                .OrderByDescending(d => d.NgayDat)
                .Take(5)
                .ToListAsync();

            return View(recentOrders);
        }

        // ==========================================
        // 3. QUẢN LÝ TÀI KHOẢN (Chỉ dành cho Admin)
        // ==========================================

        public async Task<IActionResult> Index()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin") return RedirectToAction("Index", "Home");
            
            return View(await _context.TaiKhoans.ToListAsync());
        }

        public async Task<IActionResult> Details(string id)
        {
            // Cho phép Admin HOẶC chính chủ xem hồ sơ
            var currentRole = HttpContext.Session.GetString("UserRole");
            var currentUser = HttpContext.Session.GetString("UserName");

            if (currentRole != "Admin" && currentUser != id) return RedirectToAction("Index", "Home");

            if (string.IsNullOrEmpty(id)) return NotFound();
            var taiKhoan = await _context.TaiKhoans.FirstOrDefaultAsync(m => m.TenDangNhap == id);
            if (taiKhoan == null) return NotFound();
            return View(taiKhoan);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin") return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TaiKhoan model)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin") return RedirectToAction("Index", "Home");

            ModelState.Remove("ConfirmPassword");

            if (ModelState.IsValid)
            {
                if (await _context.TaiKhoans.AnyAsync(t => t.TenDangNhap == model.TenDangNhap))
                {
                    ModelState.AddModelError("TenDangNhap", "Tên đăng nhập đã tồn tại.");
                    return View(model);
                }
                if (await _context.TaiKhoans.AnyAsync(t => t.Email.ToLower() == model.Email.Trim().ToLower()))
                {
                    ModelState.AddModelError("Email", "Email này đã được sử dụng.");
                    return View(model);
                }

                model.MatKhauHash = PasswordHasher.Hash(model.MatKhauHash);
                model.NgayTao = DateTime.Now;
                model.IsVerified = true;
                model.Otp = null;
                model.TrangThai ??= true;
                model.VaiTro = string.IsNullOrEmpty(model.VaiTro) ? "KhachHang" : model.VaiTro;

                _context.TaiKhoans.Add(model);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Đã tạo tài khoản @{model.TenDangNhap} thành công.";
                return RedirectToAction(nameof(Index));
            }
            return View(model);
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin") return RedirectToAction("Index", "Home");

            if (string.IsNullOrEmpty(id)) return NotFound();
            var taiKhoan = await _context.TaiKhoans.FindAsync(id);
            if (taiKhoan == null) return NotFound();
            return View(taiKhoan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, TaiKhoan taiKhoan)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin") return RedirectToAction("Index", "Home");
            if (id != taiKhoan.TenDangNhap) return NotFound();

            ModelState.Remove("ConfirmPassword");
            if (string.IsNullOrWhiteSpace(taiKhoan.MatKhauHash))
                ModelState.Remove("MatKhauHash");

            if (ModelState.IsValid)
            {
                // Load entity đang được theo dõi, chỉ cập nhật scalar
                var existing = await _context.TaiKhoans.FindAsync(id);
                if (existing == null) return NotFound();

                existing.HoTen       = taiKhoan.HoTen;
                existing.Email       = taiKhoan.Email;
                existing.SoDienThoai = taiKhoan.SoDienThoai;
                existing.VaiTro      = taiKhoan.VaiTro;
                existing.TrangThai   = taiKhoan.TrangThai ?? false;
                existing.IsVerified  = taiKhoan.IsVerified ?? false;

                if (!string.IsNullOrWhiteSpace(taiKhoan.MatKhauHash))
                    existing.MatKhauHash = PasswordHasher.Hash(taiKhoan.MatKhauHash);

                try
                {
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Đã cập nhật tài khoản @{id} thành công.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Lỗi khi lưu: {ex.InnerException?.Message ?? ex.Message}");
                }
            }
            return View(taiKhoan);
        }

        public async Task<IActionResult> Delete(string id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin") return RedirectToAction("Index", "Home");

            if (string.IsNullOrEmpty(id)) return NotFound();
            var taiKhoan = await _context.TaiKhoans.FirstOrDefaultAsync(m => m.TenDangNhap == id);
            if (taiKhoan == null) return NotFound();
            return View(taiKhoan);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var taiKhoan = await _context.TaiKhoans.FindAsync(id);
            if (taiKhoan == null) return NotFound();

            var donHangs = await _context.DonHangs.Where(d => d.TenDangNhap == id).ToListAsync();
            if (donHangs.Any())
            {
                var maDonHangList = donHangs.Select(d => d.MaDonHang).ToList();
                var chiTiet = await _context.ChiTietDonHangs
                    .Where(ct => maDonHangList.Contains(ct.MaDonHang))
                    .ToListAsync();
                if (chiTiet.Any()) _context.ChiTietDonHangs.RemoveRange(chiTiet);
                _context.DonHangs.RemoveRange(donHangs);
            }

            _context.TaiKhoans.Remove(taiKhoan);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Đã xóa tài khoản @{id}.";
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleTrangThai(string id)
        {
            if (HttpContext.Session.GetString("UserRole") != "Admin")
                return RedirectToAction("Index", "Home");

            var user = await _context.TaiKhoans.FindAsync(id);
            if (user != null && user.VaiTro != "Admin")
            {
                user.TrangThai = !user.TrangThai;
                await _context.SaveChangesAsync();
                var action = user.TrangThai == true ? "mở khóa" : "khóa";
                TempData["SuccessMessage"] = $"Đã {action} tài khoản @{id}.";
            }
            return RedirectToAction("Index");
        }

        // ==========================================
        // 4. HỒ SƠ CÁ NHÂN (Customer tự cập nhật, xác thực OTP)
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> HoSo()
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName)) return RedirectToAction("Login");

            var user = await _context.TaiKhoans.FindAsync(userName);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> HoSo(string hoTen, string email, string? soDienThoai)
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName)) return RedirectToAction("Login");

            var user = await _context.TaiKhoans.FindAsync(userName);
            if (user == null) return NotFound();

            if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(email))
            {
                TempData["ErrorMessage"] = "Họ tên và email không được để trống.";
                return View(user);
            }

            var emailNorm = email.Trim().ToLower();
            bool emailTaken = await _context.TaiKhoans.AnyAsync(t =>
                t.TenDangNhap != userName && t.Email.ToLower() == emailNorm);
            if (emailTaken)
            {
                TempData["ErrorMessage"] = "Email này đã được sử dụng bởi tài khoản khác.";
                return View(user);
            }

            // Lưu thay đổi vào Session, chờ xác nhận OTP
            HttpContext.Session.SetString("PendingHoTen", hoTen.Trim());
            HttpContext.Session.SetString("PendingEmail", emailNorm);
            HttpContext.Session.SetString("PendingSoDienThoai", soDienThoai?.Trim() ?? "");
            HttpContext.Session.SetString("OtpSentAt", DateTime.Now.ToString("o"));

            // Sinh OTP và gửi mail
            var otp = new Random().Next(100000, 999999).ToString();
            user.Otp = otp;
            await _context.SaveChangesAsync();

            await _emailSender.SendEmailAsync(user.Email,
                "Xác nhận thay đổi thông tin cá nhân",
                $"Mã OTP xác nhận thay đổi thông tin của bạn là: <b style='font-size:24px;letter-spacing:4px'>{otp}</b>.<br>Mã có hiệu lực trong <b>5 phút</b>.");

            TempData["Message"] = "Mã OTP đã được gửi đến email của bạn. Nhập mã để xác nhận thay đổi.";
            return RedirectToAction("XacNhanHoSo");
        }

        [HttpGet]
        public IActionResult XacNhanHoSo()
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName)) return RedirectToAction("Login");

            if (string.IsNullOrEmpty(HttpContext.Session.GetString("PendingHoTen")))
                return RedirectToAction("HoSo");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> XacNhanHoSo(string otp)
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName)) return RedirectToAction("Login");

            var user = await _context.TaiKhoans.FindAsync(userName);
            if (user == null) return NotFound();

            // Kiểm tra hết hạn OTP (5 phút)
            var sentAtStr = HttpContext.Session.GetString("OtpSentAt");
            if (sentAtStr != null && DateTime.TryParse(sentAtStr, out var sentAt)
                && DateTime.Now > sentAt.AddMinutes(5))
            {
                user.Otp = null;
                await _context.SaveChangesAsync();
                HttpContext.Session.Remove("PendingHoTen");
                HttpContext.Session.Remove("PendingEmail");
                HttpContext.Session.Remove("PendingSoDienThoai");
                HttpContext.Session.Remove("OtpSentAt");
                TempData["ErrorMessage"] = "Mã OTP đã hết hạn (5 phút). Vui lòng thực hiện lại.";
                return RedirectToAction("HoSo");
            }

            if (user.Otp != otp)
            {
                TempData["ErrorMessage"] = "Mã OTP không chính xác. Vui lòng thử lại.";
                return View();
            }

            // Áp dụng thay đổi
            var newHoTen = HttpContext.Session.GetString("PendingHoTen");
            var newEmail  = HttpContext.Session.GetString("PendingEmail");
            var newSoDT   = HttpContext.Session.GetString("PendingSoDienThoai");

            if (!string.IsNullOrEmpty(newHoTen)) user.HoTen = newHoTen;
            if (!string.IsNullOrEmpty(newEmail))  user.Email = newEmail;
            user.SoDienThoai = string.IsNullOrEmpty(newSoDT) ? null : newSoDT;
            user.Otp = null;
            await _context.SaveChangesAsync();

            // Cập nhật session tên hiển thị
            HttpContext.Session.SetString("UserTen", user.HoTen);

            HttpContext.Session.Remove("PendingHoTen");
            HttpContext.Session.Remove("PendingEmail");
            HttpContext.Session.Remove("PendingSoDienThoai");
            HttpContext.Session.Remove("OtpSentAt");

            TempData["SuccessMessage"] = "Thông tin cá nhân đã được cập nhật thành công!";
            return RedirectToAction("Details", new { id = userName });
        }

        // ==========================================
        // 5. ĐÁNH GIÁ CỦA TÔI (Chỉ cho Customer)
        // ==========================================

        [HttpGet]
        public async Task<IActionResult> DanhGiaCuaToi()
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName)) return RedirectToAction("Login");

            // Lấy tất cả MaMon từ đơn hàng đã xác nhận hoặc hoàn thành
            var maMonsInCompletedOrders = await _context.DonHangs
                .Where(d => d.TenDangNhap == userName &&
                       (d.TrangThaiDonHang == "Hoàn thành" || d.TrangThaiDonHang == "Đã xác nhận"))
                .SelectMany(d => d.ChiTietDonHangs)
                .Select(ct => ct.MaMon)
                .Distinct()
                .ToListAsync();

            var monAnDaMua = await _context.MonAns
                .Where(m => maMonsInCompletedOrders.Contains(m.MaMon))
                .ToListAsync();

            var danhGiaDict = await _context.DanhGia
                .Where(d => d.TenDangNhap == userName && maMonsInCompletedOrders.Contains(d.MaMon))
                .ToDictionaryAsync(d => d.MaMon, d => d);

            ViewBag.DanhGiaDict = danhGiaDict;

            return View(monAnDaMua);
        }

        private bool TaiKhoanExists(string id)
        {
            return _context.TaiKhoans.Any(e => e.TenDangNhap == id);
        }
    }

}