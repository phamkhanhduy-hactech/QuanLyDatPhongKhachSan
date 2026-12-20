CREATE DATABASE QLKS;
GO
USE QLKS;
GO

CREATE TABLE LOAIPHONG (
    MaLoai       INT IDENTITY(1,1) PRIMARY KEY,
    TenLoai      NVARCHAR(50)  NOT NULL,
    GiaPhong     DECIMAL(11,2) NOT NULL CHECK (GiaPhong >= 0),
    SoNguoiToiDa INT           NOT NULL CHECK (SoNguoiToiDa > 0)
);

CREATE TABLE PHONG (
    MaPhong   INT IDENTITY(1,1) PRIMARY KEY,
    SoPhong   INT          NOT NULL UNIQUE,
    Tang      TINYINT      NOT NULL,
    TrangThai NVARCHAR(20) NOT NULL DEFAULT N'Trống',
    MaLoai    INT          NOT NULL REFERENCES LOAIPHONG(MaLoai)
);

CREATE TABLE KHACHHANG (
    MaKH        INT IDENTITY(1,1) PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    CCCD        CHAR(12)      NOT NULL UNIQUE,
    SoDienThoai CHAR(11)      NULL,
    DiaChi      NVARCHAR(100) NULL,
    QuocTich    NVARCHAR(100) NULL
);

CREATE TABLE NHANVIEN (
    MaNV        CHAR(8) PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    GioiTinh    NVARCHAR(10)  NULL,
    NgaySinh    DATE          NULL,
    SoDienThoai CHAR(11)      NULL,
    ChucVu      NVARCHAR(50)  NULL
);

CREATE TABLE TAIKHOAN (
    MaTK        INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap NVARCHAR(50)  NOT NULL UNIQUE,
    MatKhau     NVARCHAR(255) NOT NULL,
    VaiTro      NVARCHAR(50)  NOT NULL,
    MaNV        CHAR(8)       NOT NULL UNIQUE REFERENCES NHANVIEN(MaNV)
);

CREATE TABLE DICHVU (
    MaDV     INT IDENTITY(1,1) PRIMARY KEY,
    TenDV    NVARCHAR(100) NOT NULL,
    DonGia   DECIMAL(11,2) NOT NULL CHECK (DonGia >= 0),
    DonViTinh NVARCHAR(20) NULL
);

CREATE TABLE VOUCHER (
    MaVoucher   INT IDENTITY(1,1) PRIMARY KEY,
    MaCode      VARCHAR(20)   NOT NULL UNIQUE,
    TenVoucher  NVARCHAR(100) NOT NULL,
    LoaiGiam    NVARCHAR(10)  NOT NULL CHECK (LoaiGiam IN (N'PhanTram', N'SoTien')),
    GiaTriGiam  DECIMAL(11,2) NOT NULL CHECK (GiaTriGiam > 0),
    NgayBatDau  DATE NOT NULL,
    NgayKetThuc DATE NOT NULL,
    SoLuong     INT  NOT NULL CHECK (SoLuong >= 0),
    DaDung      INT  NOT NULL DEFAULT 0,
    TrangThai   NVARCHAR(20) NOT NULL DEFAULT N'Hoạt động',
    CHECK (NgayKetThuc >= NgayBatDau),
    CHECK (DaDung <= SoLuong),
    CHECK (LoaiGiam <> N'PhanTram' OR GiaTriGiam <= 100)
);

CREATE TABLE HOADON (
    MaHD        INT IDENTITY(1,1) PRIMARY KEY,
    MaKH        INT     NOT NULL REFERENCES KHACHHANG(MaKH),
    MaPhong     INT     NOT NULL REFERENCES PHONG(MaPhong),
    MaNV        CHAR(8) NOT NULL REFERENCES NHANVIEN(MaNV),
    MaVoucher   INT     NULL     REFERENCES VOUCHER(MaVoucher),   -- cột thêm mới
    NgayNhan    DATE          NOT NULL,
    NgayTra     DATE          NOT NULL,
    TienPhong   DECIMAL(11,2) NOT NULL DEFAULT 0,
    TongTien    DECIMAL(11,2) NOT NULL DEFAULT 0,
    TrangThaiThanhToan NVARCHAR(20) NOT NULL,
    CHECK (NgayTra >= NgayNhan)
);

CREATE TABLE CHITIETHOADON (
    MaCT       INT IDENTITY(1,1) PRIMARY KEY,
    MaHD       INT  NOT NULL REFERENCES HOADON(MaHD),
    NgaySuDung DATE NOT NULL DEFAULT GETDATE()
);

CREATE TABLE CHITIET_DICHVU (
    MaCT      INT NOT NULL REFERENCES CHITIETHOADON(MaCT),
    MaDV      INT NOT NULL REFERENCES DICHVU(MaDV),
    SoLuong   TINYINT       NOT NULL CHECK (SoLuong > 0),
    DonGia    DECIMAL(11,2) NOT NULL,
    ThanhTien DECIMAL(11,2) NOT NULL,
    PRIMARY KEY (MaCT, MaDV)
);
GO

INSERT INTO LOAIPHONG (TenLoai, GiaPhong, SoNguoiToiDa) VALUES
(N'Phòng đơn',      500000, 1),
(N'Phòng đôi',      800000, 2),
(N'Phòng gia đình', 1200000, 4);

INSERT INTO PHONG (SoPhong, Tang, TrangThai, MaLoai) VALUES
(101, 1, N'Trống',  1),
(201, 2, N'Đang ở', 2),
(301, 3, N'Đã đặt', 3);

INSERT INTO KHACHHANG (HoTen, CCCD, SoDienThoai, DiaChi, QuocTich) VALUES
(N'Nguyễn Văn An',  '001203012345', '0912345678', N'Hà Nội',       N'Việt Nam'),
(N'Trần Thị Bình',  '079204067890', '0987654321', N'TP. Hồ Chí Minh', N'Việt Nam'),
(N'Lê Hoàng Cường', '038199011223', '0905112233', N'Thanh Hóa',    N'Việt Nam');

INSERT INTO NHANVIEN (MaNV, HoTen, GioiTinh, NgaySinh, SoDienThoai, ChucVu) VALUES
('NV000001', N'Phạm Minh Tuấn', N'Nam', '1998-05-12', '0901000001', N'Lễ tân'),
('NV000002', N'Vũ Thu Hà',      N'Nữ',  '1990-09-23', '0901000002', N'Quản lý'),
('NV000003', N'Đỗ Quang Huy',   N'Nam', '2000-01-30', '0901000003', N'Lễ tân');

INSERT INTO TAIKHOAN (TenDangNhap, MatKhau, VaiTro, MaNV) VALUES
('tuanpm',  '123456', N'Lễ tân',  'NV000001'),
('havt', '123456', N'Quản lý', 'NV000002'),
('huydq',  '123456', N'Lễ tân',  'NV000003');

INSERT INTO DICHVU (TenDV, DonGia, DonViTinh) VALUES
(N'Nước suối', 10000, N'Chai'),
(N'Giặt ủi',   50000, N'Kg'),
(N'Ăn sáng',   80000, N'Suất');

INSERT INTO VOUCHER (MaCode, TenVoucher, LoaiGiam, GiaTriGiam, NgayBatDau, NgayKetThuc, SoLuong) VALUES
('NOEL2026', N'Giảm 10% mùa Giáng sinh', N'PhanTram', 10,     '2026-12-15', '2026-12-31', 50),
('KHACHMOI', N'Giảm 200.000đ khách mới', N'SoTien',   200000, '2026-12-01', '2027-03-31', 100),
('HE2027',   N'Giảm 15% mùa hè',         N'PhanTram', 15,     '2027-06-01', '2027-08-31', 30);

INSERT INTO HOADON (MaKH, MaPhong, MaNV, MaVoucher, NgayNhan, NgayTra, TienPhong, TongTien, TrangThaiThanhToan) VALUES
(1, 1, 'NV000001', NULL, '2026-12-10', '2026-12-12', 1000000, 1050000, N'Đã thanh toán'),
(2, 2, 'NV000003', 1,    '2026-12-18', '2026-12-21', 2400000, 2304000, N'Chưa thanh toán'),
(3, 3, 'NV000001', 2,    '2026-12-20', '2026-12-22', 2400000, 2240000, N'Chưa thanh toán');

UPDATE VOUCHER SET DaDung = 1 WHERE MaVoucher IN (1, 2);

INSERT INTO CHITIETHOADON (MaHD, NgaySuDung) VALUES
(1, '2026-12-11'),
(2, '2026-12-19'),
(3, '2026-12-21');

INSERT INTO CHITIET_DICHVU (MaCT, MaDV, SoLuong, DonGia, ThanhTien) VALUES
(1, 2, 1, 50000, 50000),
(2, 3, 2, 80000, 160000),
(3, 1, 4, 10000, 40000);
GO

