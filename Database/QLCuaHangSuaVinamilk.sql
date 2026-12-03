-- =============================================================================
-- CƠ SỞ DỮ LIỆU: PHẦN MỀM QUẢN LÝ CỬA HÀNG SỮA VINAMILK (CHUẨN 3NF - 11 BẢNG)
-- Đồ án học phần Lập trình .NET - Trường Đại học Điện lực (D19CNPM5)
-- =============================================================================

IF DB_ID(N'QLCuaHangSuaVinamilk') IS NULL
BEGIN
    CREATE DATABASE QLCuaHangSuaVinamilk;
END
GO

USE QLCuaHangSuaVinamilk;
GO

-- Xóa các đối tượng cũ nếu chạy lại kịch bản
IF OBJECT_ID('TRG_TruTonKho_KhiBanHang', 'TR') IS NOT NULL DROP TRIGGER TRG_TruTonKho_KhiBanHang;
IF OBJECT_ID('SP_LayLoHangFEFO', 'P') IS NOT NULL DROP PROCEDURE SP_LayLoHangFEFO;
IF OBJECT_ID('SP_CanhBaoLoCanHan', 'P') IS NOT NULL DROP PROCEDURE SP_CanhBaoLoCanHan;
IF OBJECT_ID('ChiTietHoaDon', 'U') IS NOT NULL DROP TABLE ChiTietHoaDon;
IF OBJECT_ID('HoaDon', 'U') IS NOT NULL DROP TABLE HoaDon;
IF OBJECT_ID('ChiTietPhieuNhap', 'U') IS NOT NULL DROP TABLE ChiTietPhieuNhap;
IF OBJECT_ID('PhieuNhap', 'U') IS NOT NULL DROP TABLE PhieuNhap;
IF OBJECT_ID('LoHang', 'U') IS NOT NULL DROP TABLE LoHang;
IF OBJECT_ID('TaiKhoan', 'U') IS NOT NULL DROP TABLE TaiKhoan;
IF OBJECT_ID('KhachHang', 'U') IS NOT NULL DROP TABLE KhachHang;
IF OBJECT_ID('NhanVien', 'U') IS NOT NULL DROP TABLE NhanVien;
IF OBJECT_ID('NhaCungCap', 'U') IS NOT NULL DROP TABLE NhaCungCap;
IF OBJECT_ID('SanPham', 'U') IS NOT NULL DROP TABLE SanPham;
IF OBJECT_ID('LoaiSanPham', 'U') IS NOT NULL DROP TABLE LoaiSanPham;
GO

-- 1. Bảng LoaiSanPham
CREATE TABLE LoaiSanPham (
    MaLoai   VARCHAR(10) PRIMARY KEY,
    TenLoai  NVARCHAR(100) NOT NULL UNIQUE,
    MoTa     NVARCHAR(250) NULL
);

-- 2. Bảng SanPham
CREATE TABLE SanPham (
    MaSP        VARCHAR(15) PRIMARY KEY,
    TenSP       NVARCHAR(150) NOT NULL,
    MaLoai      VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES LoaiSanPham(MaLoai),
    DungTich_KL NVARCHAR(30) NOT NULL,
    DonViTinh   NVARCHAR(30) NOT NULL,
    GiaBan      DECIMAL(18,0) NOT NULL CHECK (GiaBan > 0),
    TrangThai   BIT NOT NULL DEFAULT 1
);

-- 3. Bảng NhaCungCap
CREATE TABLE NhaCungCap (
    MaNCC     VARCHAR(10) PRIMARY KEY,
    TenNCC    NVARCHAR(150) NOT NULL,
    DienThoai VARCHAR(15) NOT NULL,
    DiaChi    NVARCHAR(250) NULL
);

-- 4. Bảng LoHang (Quản lý Lot/Date phục vụ FEFO)
CREATE TABLE LoHang (
    MaLo        VARCHAR(20) PRIMARY KEY,
    MaSP        VARCHAR(15) NOT NULL FOREIGN KEY REFERENCES SanPham(MaSP),
    SoLoNSX     VARCHAR(30) NOT NULL,
    NgaySanXuat DATE NOT NULL,
    HanSuDung   DATE NOT NULL,
    SoLuongTon  INT NOT NULL CHECK (SoLuongTon >= 0),
    CONSTRAINT CK_LoHang_HSD CHECK (HanSuDung > NgaySanXuat)
);

-- 5. Bảng NhanVien
CREATE TABLE NhanVien (
    MaNV       VARCHAR(10) PRIMARY KEY,
    HoTen      NVARCHAR(100) NOT NULL,
    ChucVu     NVARCHAR(50) NOT NULL,
    DienThoai  VARCHAR(15) NOT NULL,
    Email      VARCHAR(100) NULL,
    NgayVaoLam DATE NOT NULL DEFAULT CAST(GETDATE() AS DATE),
    TrangThai  BIT NOT NULL DEFAULT 1
);

-- 6. Bảng TaiKhoan (Mật khẩu băm SHA-256)
CREATE TABLE TaiKhoan (
    TenDangNhap VARCHAR(50) PRIMARY KEY,
    MatKhauHash VARCHAR(64) NOT NULL,
    Quyen       NVARCHAR(30) NOT NULL CHECK (Quyen IN (N'Admin', N'BanHang', N'Kho')),
    MaNV        VARCHAR(10) NOT NULL UNIQUE FOREIGN KEY REFERENCES NhanVien(MaNV),
    TrangThai   BIT NOT NULL DEFAULT 1
);

-- 7. Bảng KhachHang
CREATE TABLE KhachHang (
    MaKH        VARCHAR(15) PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    DienThoai   VARCHAR(15) NOT NULL UNIQUE,
    DiaChi      NVARCHAR(200) NULL,
    DiemTichLuy INT NOT NULL DEFAULT 0 CHECK (DiemTichLuy >= 0)
);

-- 8. Bảng PhieuNhap
CREATE TABLE PhieuNhap (
    MaPN         VARCHAR(20) PRIMARY KEY,
    NgayNhap     DATETIME NOT NULL DEFAULT GETDATE(),
    MaNV         VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES NhanVien(MaNV),
    MaNCC        VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES NhaCungCap(MaNCC),
    TongTienNhap DECIMAL(18,0) NOT NULL DEFAULT 0
);

-- 9. Bảng ChiTietPhieuNhap (Khóa chính kết hợp 2NF)
CREATE TABLE ChiTietPhieuNhap (
    MaPN        VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES PhieuNhap(MaPN),
    MaLo        VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES LoHang(MaLo),
    SoLuongNhap INT NOT NULL CHECK (SoLuongNhap > 0),
    DonGiaNhap  DECIMAL(18,0) NOT NULL CHECK (DonGiaNhap > 0),
    PRIMARY KEY (MaPN, MaLo)
);

-- 10. Bảng HoaDon
CREATE TABLE HoaDon (
    MaHD     VARCHAR(20) PRIMARY KEY,
    NgayLap  DATETIME NOT NULL DEFAULT GETDATE(),
    MaNV     VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES NhanVien(MaNV),
    MaKH     VARCHAR(15) NULL FOREIGN KEY REFERENCES KhachHang(MaKH),
    GiamGia  DECIMAL(18,0) NOT NULL DEFAULT 0,
    TongTien DECIMAL(18,0) NOT NULL CHECK (TongTien >= 0)
);

-- 11. Bảng ChiTietHoaDon (Khóa chính kết hợp 2NF)
CREATE TABLE ChiTietHoaDon (
    MaHD      VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES HoaDon(MaHD),
    MaLo      VARCHAR(20) NOT NULL FOREIGN KEY REFERENCES LoHang(MaLo),
    SoLuong   INT NOT NULL CHECK (SoLuong > 0),
    DonGiaBan DECIMAL(18,0) NOT NULL CHECK (DonGiaBan > 0),
    ThanhTien DECIMAL(18,0) NOT NULL,
    PRIMARY KEY (MaHD, MaLo)
);
GO

-- =============================================================================
-- STORED PROCEDURES & TRIGGER NGHIỆP VỤ FEFO
-- =============================================================================

-- 1. Stored Procedure lấy danh sách lô xuất kho theo nguyên tắc FEFO
CREATE PROCEDURE SP_LayLoHangFEFO
    @MaSP VARCHAR(15)
AS
BEGIN
    SET NOCOUNT ON;
    SELECT MaLo, SoLoNSX, HanSuDung, SoLuongTon
    FROM LoHang
    WHERE MaSP = @MaSP AND SoLuongTon > 0 AND HanSuDung > CAST(GETDATE() AS DATE)
    ORDER BY HanSuDung ASC;
END;
GO

-- 2. Stored Procedure cảnh báo các lô hàng sắp hết hạn (mặc định <= 30 ngày)
CREATE PROCEDURE SP_CanhBaoLoCanHan
    @SoNgayCanhBao INT = 30
AS
BEGIN
    SET NOCOUNT ON;
    SELECT l.MaLo, sp.TenSP, l.SoLoNSX, l.HanSuDung,
           DATEDIFF(DAY, CAST(GETDATE() AS DATE), l.HanSuDung) AS SoNgayConLai,
           l.SoLuongTon
    FROM LoHang l
    INNER JOIN SanPham sp ON l.MaSP = sp.MaSP
    WHERE l.SoLuongTon > 0
      AND DATEDIFF(DAY, CAST(GETDATE() AS DATE), l.HanSuDung) <= @SoNgayCanhBao
    ORDER BY l.HanSuDung ASC;
END;
GO

-- 3. Trigger tự động kiểm tra và trừ tồn kho khi thêm ChiTietHoaDon
CREATE TRIGGER TRG_TruTonKho_KhiBanHang
ON ChiTietHoaDon
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 FROM inserted i
        INNER JOIN LoHang l ON i.MaLo = l.MaLo
        WHERE l.SoLuongTon < i.SoLuong
    )
    BEGIN
        RAISERROR (N'Số lượng tồn kho của lô hàng không đủ để xuất bán!', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

    UPDATE l
    SET l.SoLuongTon = l.SoLuongTon - i.SoLuong
    FROM LoHang l
    INNER JOIN inserted i ON l.MaLo = i.MaLo;
END;
GO

-- =============================================================================
-- DỮ LIỆU MẪU (SEED DATA) CỬA HÀNG SỮA VINAMILK (MẬT KHẨU MẶC ĐỊNH: 123456)
-- =============================================================================

INSERT INTO NhanVien (MaNV, HoTen, ChucVu, DienThoai, Email, NgayVaoLam, TrangThai) VALUES
('NV001', N'Nguyễn Thừa Khánh', N'Quản lý cửa hàng', '0901000001', 'khanh.nt@vinamilk.vn', '2025-09-01', 1),
('NV002', N'Vũ Đức Dương',      N'Nhân viên bán hàng', '0901000002', 'duong.vd@vinamilk.vn', '2025-10-01', 1),
('NV003', N'Đinh Văn Quang',    N'Nhân viên kho',      '0901000003', 'quang.dv@vinamilk.vn', '2025-10-15', 1);

INSERT INTO TaiKhoan (TenDangNhap, MatKhauHash, Quyen, MaNV, TrangThai) VALUES
('admin',   '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Admin',   'NV001', 1),
('banhang', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'BanHang', 'NV002', 1),
('kho',     '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Kho',     'NV003', 1);

INSERT INTO LoaiSanPham (MaLoai, TenLoai, MoTa) VALUES
('LSP01', N'Sữa tươi tiệt trùng & thanh trùng', N'Hộp 110ml, 180ml, 1L; thanh trùng bảo quản lạnh 2-6°C'),
('LSP02', N'Sữa bột trẻ em',                    N'Lon thiếc 400g, 800g, 850g; quản lý chặt mã lô NSX'),
('LSP03', N'Sữa bột người lớn & dinh dưỡng',    N'Lon 400g, 900g; khách mua định kỳ theo liệu trình'),
('LSP04', N'Sữa chua ăn & sữa chua uống',       N'Bảo quản lạnh liên tục, HSD 30-45 ngày'),
('LSP05', N'Sữa thực vật & nước giải khát',     N'Sữa 9 loại hạt, đậu nành, yến mạch'),
('LSP06', N'Sữa đặc & sản phẩm chế biến',       N'Ông Thọ, Ngôi Sao Phương Nam');

INSERT INTO SanPham (MaSP, TenSP, MaLoai, DungTich_KL, DonViTinh, GiaBan, TrangThai) VALUES
('SP001', N'Sữa tươi Vinamilk Green Farm',     'LSP01', N'180ml', N'Thùng 48 hộp', 385000, 1),
('SP002', N'Sữa tươi 100% Không đường',        'LSP01', N'1L',    N'Hộp',           36000, 1),
('SP003', N'Sữa bột Optimum A2 Pro+',          'LSP02', N'800g',  N'Lon',          550000, 1),
('SP004', N'Sữa bột Sure Prevent Gold',        'LSP03', N'900g',  N'Lon',          620000, 1),
('SP005', N'Sữa chua ăn Vinamilk Có đường',    'LSP04', N'100g',  N'Lốc 4 hộp',     28000, 1),
('SP006', N'Sữa chua uống men sống Probi',     'LSP04', N'65ml',  N'Lốc 5 chai',    25000, 1),
('SP007', N'Sữa 9 loại hạt Vinamilk Super Nut','LSP05', N'180ml', N'Lốc 4 hộp',     42000, 1),
('SP008', N'Sữa đặc Ông Thọ Đỏ',               'LSP06', N'380g',  N'Lon',           26000, 1);

INSERT INTO NhaCungCap (MaNCC, TenNCC, DienThoai, DiaChi) VALUES
('NCC01', N'Tổng kho Vinamilk Miền Bắc (Tiên Sơn)', '02438889999', N'KCN Tiên Sơn, Từ Sơn, Bắc Ninh'),
('NCC02', N'Chi nhánh phân phối Vinamilk Hà Nội',   '02437776666', N'Quận Cầu Giấy, TP. Hà Nội');

INSERT INTO KhachHang (MaKH, HoTen, DienThoai, DiaChi, DiemTichLuy) VALUES
('KH001', N'Trần Thị Minh Anh', '0912345678', N'Hoàng Quốc Việt, Cầu Giấy, Hà Nội', 120),
('KH002', N'Lê Hoàng Nam',      '0987654321', N'Phạm Văn Đồng, Bắc Từ Liêm, Hà Nội', 45);

-- Seed Lô hàng (gồm 2 lô SP001 test FEFO và lô cận hạn <= 10 ngày / <= 30 ngày test cảnh báo)
INSERT INTO LoHang (MaLo, MaSP, SoLoNSX, NgaySanXuat, HanSuDung, SoLuongTon) VALUES
('LO-GF-01', 'SP001', 'VNM-GF2601', DATEADD(DAY, -20, CAST(GETDATE() AS DATE)), DATEADD(DAY, 120, CAST(GETDATE() AS DATE)), 15),
('LO-GF-02', 'SP001', 'VNM-GF2602', DATEADD(DAY, -5,  CAST(GETDATE() AS DATE)), DATEADD(DAY, 180, CAST(GETDATE() AS DATE)), 30),
('LO-ST-01', 'SP002', 'VNM-ST2601', DATEADD(DAY, -10, CAST(GETDATE() AS DATE)), DATEADD(DAY, 22,  CAST(GETDATE() AS DATE)), 18),
('LO-OP-01', 'SP003', 'VNM-OP2601', DATEADD(DAY, -30, CAST(GETDATE() AS DATE)), DATEADD(DAY, 300, CAST(GETDATE() AS DATE)), 25),
('LO-SP-01', 'SP004', 'VNM-SP2601', DATEADD(DAY, -25, CAST(GETDATE() AS DATE)), DATEADD(DAY, 280, CAST(GETDATE() AS DATE)), 20),
('LO-SC-01', 'SP005', 'VNM-SC2601', DATEADD(DAY, -32, CAST(GETDATE() AS DATE)), DATEADD(DAY, 8,   CAST(GETDATE() AS DATE)), 12),
('LO-PR-01', 'SP006', 'VNM-PR2601', DATEADD(DAY, -15, CAST(GETDATE() AS DATE)), DATEADD(DAY, 25,  CAST(GETDATE() AS DATE)), 40),
('LO-SN-01', 'SP007', 'VNM-SN2601', DATEADD(DAY, -10, CAST(GETDATE() AS DATE)), DATEADD(DAY, 150, CAST(GETDATE() AS DATE)), 35),
('LO-OT-01', 'SP008', 'VNM-OT2601', DATEADD(DAY, -20, CAST(GETDATE() AS DATE)), DATEADD(DAY, 240, CAST(GETDATE() AS DATE)), 60);

-- Seed 1 phiếu nhập và 2 hóa đơn mẫu để Dashboard & Biểu đồ có dữ liệu ngay khi mở
INSERT INTO PhieuNhap (MaPN, NgayNhap, MaNV, MaNCC, TongTienNhap) VALUES
('PN20261201-001', DATEADD(DAY, -2, GETDATE()), 'NV003', 'NCC01', 14800000);

INSERT INTO ChiTietPhieuNhap (MaPN, MaLo, SoLuongNhap, DonGiaNhap) VALUES
('PN20261201-001', 'LO-GF-01', 20, 320000),
('PN20261201-001', 'LO-OP-01', 18, 466667);

INSERT INTO HoaDon (MaHD, NgayLap, MaNV, MaKH, GiamGia, TongTien) VALUES
('HD20261203-001', GETDATE(), 'NV002', 'KH001', 20000, 1300000),
('HD20261203-002', GETDATE(), 'NV002', NULL,      0,  676000);

INSERT INTO ChiTietHoaDon (MaHD, MaLo, SoLuong, DonGiaBan, ThanhTien) VALUES
('HD20261203-001', 'LO-GF-01', 2, 385000, 770000),
('HD20261203-001', 'LO-OP-01', 1, 550000, 550000),
('HD20261203-002', 'LO-SP-01', 1, 620000, 620000),
('HD20261203-002', 'LO-SC-01', 2,  28000,  56000);
GO
