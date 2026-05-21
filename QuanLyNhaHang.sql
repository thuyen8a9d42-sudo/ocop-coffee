-- =============================================================
-- OCOP COFFEE - Nhà hàng Ẩm Thực Tri Tôn, An Giang
-- Script khởi tạo toàn bộ database QuanLyNhaHang
-- =============================================================

CREATE DATABASE QuanLyNhaHang;
GO
USE QuanLyNhaHang;
GO

-- ============================================================
-- 1. TẠO CÁC BẢNG
-- ============================================================

CREATE TABLE LoaiMonAn (
    MaLoai   VARCHAR(10)    PRIMARY KEY,
    TenLoai  NVARCHAR(100)  NOT NULL,
    MaLoaiCha VARCHAR(10)   NULL,
    MoTa     NVARCHAR(500),
    CONSTRAINT FK_Loai_Parent FOREIGN KEY (MaLoaiCha) REFERENCES LoaiMonAn(MaLoai)
);
GO

CREATE TABLE MonAn (
    MaMon      VARCHAR(20)    PRIMARY KEY,
    MaLoai     VARCHAR(10)    NOT NULL,
    TenMon     NVARCHAR(200)  NOT NULL,
    GiaBan     DECIMAL(18, 2) NOT NULL,
    MoTaNgan   NVARCHAR(500),
    ChiTiet    NVARCHAR(MAX),
    HinhAnh    NVARCHAR(MAX)  DEFAULT 'default_food.jpg',
    TrangThai  BIT            DEFAULT 1,
    SoLuongTon INT            DEFAULT 0,
    CONSTRAINT FK_MonAn_Loai FOREIGN KEY (MaLoai) REFERENCES LoaiMonAn(MaLoai)
);
GO

CREATE TABLE TaiKhoan (
    TenDangNhap VARCHAR(50)  PRIMARY KEY,
    MatKhauHash VARCHAR(255) NOT NULL,
    HoTen       NVARCHAR(100) NOT NULL,
    Email       VARCHAR(100) UNIQUE NOT NULL,
    SoDienThoai VARCHAR(15),
    VaiTro      VARCHAR(20)  DEFAULT 'KhachHang',
    OTP         VARCHAR(10)  NULL,
    IsVerified  BIT          DEFAULT 0,
    NgayTao     DATETIME     DEFAULT GETDATE(),
    TrangThai   BIT          DEFAULT 1
);
GO

CREATE TABLE DonHang (
    MaDonHang       INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap     VARCHAR(50)    NOT NULL,
    NgayDat         DATETIME       DEFAULT GETDATE(),
    TongTien        DECIMAL(18,2),
    TrangThaiDonHang NVARCHAR(50)  DEFAULT N'Chờ xác nhận',
    GhiChu          NVARCHAR(500),
    MaQR_ThanhToan  NVARCHAR(MAX),
    CONSTRAINT FK_DonHang_TaiKhoan FOREIGN KEY (TenDangNhap) REFERENCES TaiKhoan(TenDangNhap)
);
GO

CREATE TABLE ChiTietDonHang (
    MaDonHang       INT,
    MaMon           VARCHAR(20),
    SoLuong         INT           NOT NULL,
    GiaTaiThoiDiem  DECIMAL(18,2),
    PRIMARY KEY (MaDonHang, MaMon),
    CONSTRAINT FK_CTDH_DonHang FOREIGN KEY (MaDonHang) REFERENCES DonHang(MaDonHang),
    CONSTRAINT FK_CTDH_MonAn   FOREIGN KEY (MaMon)     REFERENCES MonAn(MaMon)
);
GO

CREATE TABLE DanhGia (
    MaDG           INT IDENTITY(1,1) PRIMARY KEY,
    MaMon          VARCHAR(20)   NOT NULL,
    TenDangNhap    VARCHAR(50)   NOT NULL,
    NoiDung        NVARCHAR(MAX) NOT NULL,
    SoSao          INT           CHECK (SoSao BETWEEN 1 AND 5),
    NgayBinhLuan   DATETIME      DEFAULT GETDATE(),
    TrangThaiDuyet BIT           DEFAULT 0,
    CONSTRAINT FK_DanhGia_MonAn    FOREIGN KEY (MaMon)       REFERENCES MonAn(MaMon),
    CONSTRAINT FK_DanhGia_TaiKhoan FOREIGN KEY (TenDangNhap) REFERENCES TaiKhoan(TenDangNhap)
);
GO

CREATE TABLE LienHe (
    MaLienHe INT IDENTITY(1,1) PRIMARY KEY,
    HoTen    NVARCHAR(100),
    Email    VARCHAR(100),
    TieuDe   NVARCHAR(200),
    NoiDung  NVARCHAR(MAX),
    NgayGui  DATETIME DEFAULT GETDATE()
);
GO

CREATE TABLE ThongTinWebsite (
    ID                 INT PRIMARY KEY,
    TenNhaHang         NVARCHAR(200),
    DiaChi             NVARCHAR(500),
    Hotline            VARCHAR(20),
    EmailLienHe        VARCHAR(100),
    GoogleMapHTML      NVARCHAR(MAX),
    BaiVietGioiThieu   NVARCHAR(MAX),
    Logo               NVARCHAR(MAX)
);
GO

CREATE TABLE GioHang (
    MaGioHang   INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap VARCHAR(50) NOT NULL,
    MaMon       VARCHAR(20) NOT NULL,
    SoLuong     INT         NOT NULL DEFAULT 1 CHECK (SoLuong > 0),
    NgayThem    DATETIME    DEFAULT GETDATE(),
    CONSTRAINT FK_GioHang_TaiKhoan FOREIGN KEY (TenDangNhap) REFERENCES TaiKhoan(TenDangNhap),
    CONSTRAINT FK_GioHang_MonAn    FOREIGN KEY (MaMon)       REFERENCES MonAn(MaMon)
);
GO

-- ============================================================
-- 2. DỮ LIỆU DANH MỤC MÓN ĂN
-- ============================================================

INSERT INTO LoaiMonAn (MaLoai, TenLoai, MaLoaiCha, MoTa) VALUES
('DT',  N'Điểm Tâm',     NULL, N'Phục vụ sáng'),
('GA',  N'Gà Ta',         NULL, N'Gà thả vườn đặc sản'),
('CA',  N'Món Cá',        NULL, N'Cá tươi sống các loại'),
('NU',  N'Đồ Nướng',      NULL, N'Các món nướng tại bàn'),
('LAU', N'Lẩu',           NULL, N'Lẩu các loại'),
('DU',  N'Nước Uống',     NULL, N'Cà phê và nước giải khát'),
('DS',  N'Đặc Sản OCOP',  NULL, N'Món ăn đặc sắc nhất của quán');
GO

-- ============================================================
-- 3. DỮ LIỆU MÓN ĂN
-- ============================================================

INSERT INTO MonAn (MaMon, MaLoai, TenMon, GiaBan, MoTaNgan, ChiTiet, HinhAnh, TrangThai, SoLuongTon) VALUES
('DT01', 'DT',  N'Cơm sườn + ốp la',                40000,  N'Cơm tấm sườn nướng kèm trứng ốp la',      N'<p>Cơm tấm sườn nướng thơm ngon, sườn được ướp vị truyền thống.</p>',          'comtam.jpg',  1, 100),
('DT02', 'DT',  N'Hủ tiếu Sa Đéc xương/ Hải sản',   40000,  N'Hủ tiếu đặc sản Sa Đéc',                   N'<p>Nước dùng thanh ngọt từ xương, sợi hủ tiếu dai đặc trưng Sa Đéc.</p>',      'vit.jpg',     1, 100),
('GA01', 'GA',  N'Gà đốt',                           330000, N'Gà đốt Ô Thum đặc sản An Giang',           N'<p>Gà đốt Ô Thum nổi tiếng với lớp da giòn, thịt ngọt lịm.</p>',              'gadot.jpg',   1, 100),
('GA02', 'GA',  N'Gà nấu lá chúc',                   380000, N'Gà ta nấu với lá chúc thơm nồng',          N'<p>Lá chúc là linh hồn của món ăn vùng Bảy Núi.</p>',                          'gadot1.jpg',  1, 100),
('CA01', 'CA',  N'Mắm cá lóc chiên',                 200000, N'Mắm cá lóc đặc sản chiên thơm',            N'<p>Mắm cá lóc ăn kèm với rau sống và cơm nóng là tuyệt phẩm.</p>',            'ca1.jpg',     1, 100),
('CA02', 'CA',  N'Cá lóc nướng/chiên/kho tộ',        150000, N'Chế biến theo yêu cầu',                    N'<p>Cá lóc đồng tươi sống, thịt chắc.</p>',                                     'ca2.jpg',     1, 100),
('NU01', 'NU',  N'Trâu nướng muối ớt/ sa tế',        170000, N'Thịt trâu tươi nướng cay nồng',            N'<p>Thịt trâu tươi được chọn lọc kỹ càng.</p>',                                 'bo1.jpg',     1, 100),
('GO01', 'NU',  N'Gỏi sầu đâu Ocop',                 150000, N'Gỏi sầu đâu đặc sản miền Tây',             N'<p>Vị đắng nhẹ của sầu đâu hòa quyện cùng cá khô mặn mặn.</p>',              'goi.jpg',     1, 100),
('LA01', 'LAU', N'Lẩu mắm',                          280000, N'Lẩu mắm cá linh đặc sản',                  N'<p>Lẩu mắm đậm đà với hơn 10 loại rau rừng miền Tây.</p>',                    'lau1.jpg',    1, 100),
('LA02', 'LAU', N'Lẩu lươn chua cay',                280000, N'Lươn đồng nấu chua cay',                   N'<p>Lươn đồng tự nhiên, thịt dai ngon.</p>',                                    'Lau2.jpg',    1, 100),
('DS01', 'DS',  N'Nấm mối xào tỏi',                  250000, N'Nấm mối thiên nhiên xào tỏi',              N'<p>Nấm mối chỉ có theo mùa, vị ngọt tự nhiên vô cùng quý giá.</p>',           'nammoi.jpg',  1, 100),
('DS02', 'DS',  N'Ốc núi hấp xả',                    200000, N'Ốc núi giòn ngọt hấp xả',                  N'<p>Ốc núi vùng Thất Sơn giòn sần sật.</p>',                                    'SauDau.jpg',  1, 100),
('DU01', 'DU',  N'Cafe muối',                         30000,  N'Cafe kem muối hot trend',                   N'<p>Vị mặn nhẹ của kem muối hòa quyện cùng cafe đậm đà.</p>',                  'camuoi.jpg',  1, 100),
('DU02', 'DU',  N'Trà chanh giã tay',                 20000,  N'Trà chanh tươi giã tay',                   N'<p>Trà chanh thơm mát, giải nhiệt tức thì.</p>',                               'trachanh.jpg',1, 100);
GO

-- ============================================================
-- 4. TÀI KHOẢN MẶC ĐỊNH
-- ============================================================

INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, HoTen, Email, VaiTro, IsVerified, TrangThai) VALUES
('admin_boss', 'Admin@12345',  N'Nguyễn Quản Trị', 'admin@restaurant.com', 'Admin',      1, 1),
('khach01',    'User@12345',   N'Trần Văn Khách',  'khach01@gmail.com',    'KhachHang',  1, 1);
GO

-- ============================================================
-- 5. THÔNG TIN WEBSITE
-- ============================================================

INSERT INTO ThongTinWebsite (ID, TenNhaHang, DiaChi, Hotline, EmailLienHe, GoogleMapHTML, BaiVietGioiThieu) VALUES
(1,
 N'Nhà hàng OCOP COFFEE Ẩm Thực',
 N'Hồ Soài Check - Tri Tôn - An Giang',
 '0375565898',
 'thuyen8a9d4@gmail.com',
 N'<iframe src="https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d15699.418042533816!2d104.9745585!3d10.3535085!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3109859f79577771%3A0x64b855909893d50!2zSOG7kyBTb8OgaSBDaGVr!5e0!3m2!1svi!2svn!4v1700000000000!5m2!1svi!2svn" width="100%" height="450" style="border:0;" allowfullscreen="" loading="lazy"></iframe>',
 N'Chào mừng đến với OCOP COFFEE, cầu chúc các vị quan khách có những phút giây thật tuyệt vời khi ghé lại.');
GO

-- ============================================================
-- 6. DỮ LIỆU MẪU - ĐÁNH GIÁ
-- ============================================================

INSERT INTO DanhGia (MaMon, TenDangNhap, NoiDung, SoSao, NgayBinhLuan, TrangThaiDuyet) VALUES
('GA01', 'khach01', N'Món gà đốt Ô Thum rất ngon, da giòn thịt ngọt!',        5, GETDATE(), 1),
('DT01', 'khach01', N'Cơm sườn hơi ít cơm nhưng vị rất vừa miệng.',           4, GETDATE(), 1),
('CA01', 'khach01', N'Mắm cá lóc chiên tuyệt vời, chuẩn vị miền Tây.',        5, GETDATE(), 1);
GO

-- ============================================================
-- 7. KIỂM TRA KẾT QUẢ
-- ============================================================

SELECT MaMon, TenMon, HinhAnh, SoLuongTon, TrangThai FROM MonAn ORDER BY MaMon;
GO
