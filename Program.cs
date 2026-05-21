using BaoCaoCuoiKy.Models;
using BaoCaoCuoiKy.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ==========================================================
// 1. CẤU HÌNH DỊCH VỤ (SERVICES)
// ==========================================================

// Cấu hình Database Connection (Railway dùng DATABASE_URL, local dùng appsettings)
var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
string connectionString;
if (!string.IsNullOrEmpty(databaseUrl))
{
    // Chuyển đổi postgresql://user:pass@host:port/db sang Npgsql format
    var uri = new Uri(databaseUrl);
    var userInfo = uri.UserInfo.Split(':');
    connectionString = $"Host={uri.Host};Port={uri.Port};Database={uri.AbsolutePath.TrimStart('/')};Username={userInfo[0]};Password={userInfo[1]};SSL Mode=Require;Trust Server Certificate=true";
}
else
{
    connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
}
builder.Services.AddDbContext<QuanLyNhaHangContext>(options => options.UseNpgsql(connectionString));

// Cấu hình dịch vụ Cookie Authentication (Xác thực đăng nhập)
builder.Services.AddAuthentication("MyCookieAuth")
    .AddCookie("MyCookieAuth", options =>
    {
        options.Cookie.Name = "UserLoginCookie";
        options.LoginPath = "/TaiKhoan/Login";         // Chuyển hướng nếu truy cập trang yêu cầu đăng nhập
        options.AccessDeniedPath = "/Home/Error";      // Chuyển hướng nếu không đủ quyền
        options.ExpireTimeSpan = TimeSpan.FromHours(24); // Cookie tồn tại 24 giờ
    });

// Cấu hình Session (Ghi nhớ thông tin tạm thời như UserName, UserTen, Role)
builder.Services.AddSession(options => {
    options.IdleTimeout = TimeSpan.FromMinutes(30);    // Hết hạn sau 30 phút không thao tác
    options.Cookie.HttpOnly = true;                    // Bảo mật tránh script tấn công
    options.Cookie.IsEssential = true;                 // Bắt buộc phải có để ứng dụng chạy đúng
});

// Thêm dịch vụ MVC (Controllers with Views)
builder.Services.AddControllersWithViews();

// Đăng ký dịch vụ gửi Email
builder.Services.AddTransient<IEmailSender, EmailSender>();

// Hỗ trợ truy cập HttpContext/Session trong View hoặc Class khác
builder.Services.AddHttpContextAccessor();

// Khi chạy local: lắng nghe port 5006. Khi deploy Azure: Azure tự quản lý port.
var port = Environment.GetEnvironmentVariable("PORT") ?? "5006";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();

// ==========================================================
// 2. CẤU HÌNH PIPELINE (MIDDLEWARE)
// ==========================================================


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseStaticFiles();

app.UseRouting();

// --- THỨ TỰ MIDDLEWARE CỰC KỲ QUAN TRỌNG ---
app.UseSession();        // 1. Phải nạp Session trước để Authentication có thể dùng thông tin Session
app.UseAuthentication(); // 2. Xác thực (Bạn là ai?)
app.UseAuthorization();  // 3. Phân quyền (Bạn được làm gì?)
// -------------------------------------------

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


// Tự động khởi tạo database và seed data khi deploy lên Azure
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<QuanLyNhaHangContext>();

    // Tạo schema nếu database trống (lần đầu deploy lên Azure)
    try { db.Database.EnsureCreated(); } catch { }

    // Seed danh mục món ăn nếu chưa có
    try
    {
        if (!db.LoaiMonAns.Any())
        {
            db.LoaiMonAns.AddRange(
                new LoaiMonAn { MaLoai = "DT",  TenLoai = "Điểm Tâm",      MoTa = "Phục vụ sáng" },
                new LoaiMonAn { MaLoai = "GA",  TenLoai = "Gà Ta",           MoTa = "Gà thả vườn đặc sản" },
                new LoaiMonAn { MaLoai = "CA",  TenLoai = "Món Cá",          MoTa = "Cá tươi sống các loại" },
                new LoaiMonAn { MaLoai = "NU",  TenLoai = "Đồ Nướng",        MoTa = "Các món nướng tại bàn" },
                new LoaiMonAn { MaLoai = "LAU", TenLoai = "Lẩu",             MoTa = "Lẩu các loại" },
                new LoaiMonAn { MaLoai = "DU",  TenLoai = "Nước Uống",       MoTa = "Cà phê và nước giải khát" },
                new LoaiMonAn { MaLoai = "DS",  TenLoai = "Đặc Sản OCOP",    MoTa = "Món ăn đặc sắc nhất của quán" }
            );
            await db.SaveChangesAsync();
        }
    }
    catch { }

    // Seed món ăn nếu chưa có
    try
    {
        if (!db.MonAns.Any())
        {
            db.MonAns.AddRange(
                new MonAn { MaMon = "DT01", MaLoai = "DT",  TenMon = "Cơm sườn + ốp la",              GiaBan = 40000,  MoTaNgan = "Cơm tấm sườn nướng kèm trứng ốp la",  HinhAnh = "comtam.jpg",   TrangThai = true, SoLuongTon = 100, ChiTiet = "<p>Cơm tấm sườn nướng thơm ngon.</p>" },
                new MonAn { MaMon = "DT02", MaLoai = "DT",  TenMon = "Hủ tiếu Sa Đéc xương/ Hải sản", GiaBan = 40000,  MoTaNgan = "Hủ tiếu đặc sản Sa Đéc",               HinhAnh = "vit.jpg",      TrangThai = true, SoLuongTon = 100, ChiTiet = "<p>Nước dùng thanh ngọt từ xương.</p>" },
                new MonAn { MaMon = "GA01", MaLoai = "GA",  TenMon = "Gà đốt",                         GiaBan = 330000, MoTaNgan = "Gà đốt Ô Thum đặc sản An Giang",       HinhAnh = "gadot.jpg",    TrangThai = true, SoLuongTon = 100, ChiTiet = "<p>Gà đốt Ô Thum nổi tiếng với lớp da giòn.</p>" },
                new MonAn { MaMon = "GA02", MaLoai = "GA",  TenMon = "Gà nấu lá chúc",                 GiaBan = 380000, MoTaNgan = "Gà ta nấu với lá chúc thơm nồng",      HinhAnh = "gadot1.jpg",   TrangThai = true, SoLuongTon = 100, ChiTiet = "<p>Lá chúc là linh hồn của món ăn vùng Bảy Núi.</p>" },
                new MonAn { MaMon = "CA01", MaLoai = "CA",  TenMon = "Mắm cá lóc chiên",               GiaBan = 200000, MoTaNgan = "Mắm cá lóc đặc sản chiên thơm",        HinhAnh = "ca1.jpg",      TrangThai = true, SoLuongTon = 100, ChiTiet = "<p>Mắm cá lóc ăn kèm rau sống và cơm nóng.</p>" },
                new MonAn { MaMon = "CA02", MaLoai = "CA",  TenMon = "Cá lóc nướng/chiên/kho tộ",     GiaBan = 150000, MoTaNgan = "Chế biến theo yêu cầu",                 HinhAnh = "ca2.jpg",      TrangThai = true, SoLuongTon = 100, ChiTiet = "<p>Cá lóc đồng tươi sống, thịt chắc.</p>" },
                new MonAn { MaMon = "NU01", MaLoai = "NU",  TenMon = "Trâu nướng muối ớt/ sa tế",     GiaBan = 170000, MoTaNgan = "Thịt trâu tươi nướng cay nồng",         HinhAnh = "bo1.jpg",      TrangThai = true, SoLuongTon = 100, ChiTiet = "<p>Thịt trâu tươi được chọn lọc kỹ càng.</p>" },
                new MonAn { MaMon = "GO01", MaLoai = "NU",  TenMon = "Gỏi sầu đâu Ocop",              GiaBan = 150000, MoTaNgan = "Gỏi sầu đâu đặc sản miền Tây",         HinhAnh = "goi.jpg",      TrangThai = true, SoLuongTon = 100, ChiTiet = "<p>Vị đắng nhẹ của sầu đâu hòa quyện cùng cá khô.</p>" },
                new MonAn { MaMon = "LA01", MaLoai = "LAU", TenMon = "Lẩu mắm",                       GiaBan = 280000, MoTaNgan = "Lẩu mắm cá linh đặc sản",              HinhAnh = "lau1.jpg",     TrangThai = true, SoLuongTon = 100, ChiTiet = "<p>Lẩu mắm đậm đà với hơn 10 loại rau rừng miền Tây.</p>" },
                new MonAn { MaMon = "LA02", MaLoai = "LAU", TenMon = "Lẩu lươn chua cay",             GiaBan = 280000, MoTaNgan = "Lươn đồng nấu chua cay",               HinhAnh = "Lau2.jpg",     TrangThai = true, SoLuongTon = 100, ChiTiet = "<p>Lươn đồng tự nhiên, thịt dai ngon.</p>" },
                new MonAn { MaMon = "DS01", MaLoai = "DS",  TenMon = "Nấm mối xào tỏi",               GiaBan = 250000, MoTaNgan = "Nấm mối thiên nhiên xào tỏi",          HinhAnh = "nammoi.jpg",   TrangThai = true, SoLuongTon = 100, ChiTiet = "<p>Nấm mối chỉ có theo mùa, vị ngọt tự nhiên quý giá.</p>" },
                new MonAn { MaMon = "DS02", MaLoai = "DS",  TenMon = "Ốc núi hấp xả",                 GiaBan = 200000, MoTaNgan = "Ốc núi giòn ngọt hấp xả",              HinhAnh = "oc.jpg",       TrangThai = true, SoLuongTon = 100, ChiTiet = "<p>Ốc núi vùng Thất Sơn giòn sần sật.</p>" },
                new MonAn { MaMon = "DU01", MaLoai = "DU",  TenMon = "Cafe muối",                     GiaBan = 30000,  MoTaNgan = "Cafe kem muối hot trend",               HinhAnh = "camuoi.jpg",   TrangThai = true, SoLuongTon = 100, ChiTiet = "<p>Vị mặn nhẹ của kem muối hòa quyện cùng cafe đậm đà.</p>" },
                new MonAn { MaMon = "DU02", MaLoai = "DU",  TenMon = "Trà chanh giã tay",             GiaBan = 20000,  MoTaNgan = "Trà chanh tươi giã tay",               HinhAnh = "trachanh.jpg", TrangThai = true, SoLuongTon = 100, ChiTiet = "<p>Trà chanh thơm mát, giải nhiệt tức thì.</p>" }
            );
            await db.SaveChangesAsync();
        }
    }
    catch { }

    // Seed tài khoản admin nếu chưa có
    try
    {
        if (!db.TaiKhoans.Any(t => t.VaiTro == "Admin"))
        {
            db.TaiKhoans.Add(new TaiKhoan
            {
                TenDangNhap = "admin_boss",
                MatKhauHash = PasswordHasher.Hash("Admin@12345"),
                HoTen = "Nguyễn Quản Trị",
                Email = "admin@restaurant.com",
                VaiTro = "Admin",
                IsVerified = true,
                TrangThai = true
            });
            await db.SaveChangesAsync();
        }
    }
    catch { }

    // Seed thông tin website nếu chưa có
    try
    {
        if (!db.ThongTinWebsites.Any())
        {
                   db.ThongTinWebsites.Add(new ThongTinWebsite
            {
                Id = 1,
                TenNhaHang = "Nhà hàng OCOP COFFEE Ẩm Thực",
                DiaChi = "Hồ Soài Check - Tri Tôn - An Giang",
                Hotline = "0375565898",
                EmailLienHe = "thuyen8a9d4@gmail.com",
                GoogleMapHtml = "<iframe src=\"https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d15699.418042533816!2d104.9745585!3d10.3535085!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3109859f79577771%3A0x64b855909893d50!2zSOG7kyBTb8OgaSBDaGVr!5e0!3m2!1svi!2svn!4v1700000000000!5m2!1svi!2svn\" width=\"100%\" height=\"450\" style=\"border:0;\" allowfullscreen=\"\" loading=\"lazy\"></iframe>",
                BaiVietGioiThieu = "Chào mừng đến với OCOP COFFEE, cầu chúc các vị quan khách có những phút giây thật tuyệt vời khi ghé lại."
            });
            await db.SaveChangesAsync();
        }
    }
    catch { }

    // Cập nhật ảnh và tồn kho
    try
    {
        var imageMap = new Dictionary<string, string>
        {
            ["DT01"] = "comtam.jpg",
            ["DT02"] = "vit.jpg",
            ["GA01"] = "gadot.jpg",
            ["GA02"] = "gadot1.jpg",
            ["CA01"] = "ca1.jpg",
            ["CA02"] = "ca2.jpg",
            ["NU01"] = "bo1.jpg",
            ["GO01"] = "goi.jpg",
            ["LA01"] = "lau1.jpg",
            ["LA02"] = "Lau2.jpg",
            ["DS01"] = "nammoi.jpg",
            ["DS02"] = "oc.jpg",
            ["DU01"] = "camuoi.jpg",
        };

        bool changed = false;
        foreach (var (maMon, hinhAnh) in imageMap)
        {
            var mon = await db.MonAns.FindAsync(maMon);
            if (mon == null) continue;
            if (mon.HinhAnh != hinhAnh)   { mon.HinhAnh   = hinhAnh; changed = true; }
            if ((mon.SoLuongTon ?? 0) < 1) { mon.SoLuongTon = 100;   changed = true; }
            if (mon.TrangThai != true)     { mon.TrangThai  = true;   changed = true; }
        }
        if (changed) await db.SaveChangesAsync();
    }
    catch { /* bỏ qua nếu DB chưa sẵn sàng */ }

    // Tự động hash lại mật khẩu plain-text khi khởi động lần đầu
    try
    {
        var allUsers = await db.TaiKhoans.ToListAsync();
        bool pwChanged = false;
        foreach (var u in allUsers)
        {
            // Nếu mật khẩu chưa phải SHA-256 (không phải 64 ký tự hex)
            if (!string.IsNullOrEmpty(u.MatKhauHash) && u.MatKhauHash.Length != 64)
            {
                u.MatKhauHash = BaoCaoCuoiKy.Services.PasswordHasher.Hash(u.MatKhauHash);
                pwChanged = true;
            }
        }
        if (pwChanged) await db.SaveChangesAsync();
    }
    catch { }
}

app.Run();