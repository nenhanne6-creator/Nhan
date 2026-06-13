CREATE DATABASE QuanLyThuChi;
GO

USE QuanLyThuChi;
GO

--------------------------------
-- TAI KHOAN
--------------------------------

CREATE TABLE TaiKhoan
(
    MaTaiKhoan INT IDENTITY(1,1) PRIMARY KEY,

    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,

    MatKhau NVARCHAR(255) NOT NULL,

    HoTen NVARCHAR(100) NOT NULL,

    Email NVARCHAR(100),

    VaiTro NVARCHAR(20)
    CONSTRAINT DF_TK_VaiTro
    DEFAULT('User'),

    TrangThai BIT
    CONSTRAINT DF_TK_TrangThai
    DEFAULT(1)
);
GO

ALTER TABLE TaiKhoan
ADD CONSTRAINT CK_TK_VaiTro
CHECK(VaiTro IN('Admin','User'));
GO

--------------------------------
-- DANH MUC
--------------------------------

CREATE TABLE DanhMuc
(
    MaDanhMuc INT IDENTITY(1,1)
    PRIMARY KEY,

    TenDanhMuc NVARCHAR(100)
    NOT NULL,

    LoaiDanhMuc NVARCHAR(10)
    NOT NULL
);
GO

ALTER TABLE DanhMuc
ADD CONSTRAINT CK_DM_Loai
CHECK(LoaiDanhMuc IN('Thu','Chi'));
GO

--------------------------------
-- VI TIEN
--------------------------------

CREATE TABLE ViTien
(
    MaVi INT IDENTITY(1,1)
    PRIMARY KEY,

    TenVi NVARCHAR(100)
    NOT NULL,

    SoDu DECIMAL(18,2)
    DEFAULT(0),

    MaTaiKhoan INT
    NOT NULL,

    CONSTRAINT FK_VI_TK
    FOREIGN KEY(MaTaiKhoan)
    REFERENCES TaiKhoan(MaTaiKhoan)
    ON DELETE CASCADE
);
GO

ALTER TABLE ViTien
ADD CONSTRAINT CK_VI_SODU
CHECK(SoDu>=0);
GO

--------------------------------
-- GIAO DICH
--------------------------------

CREATE TABLE GiaoDich
(
    MaGiaoDich INT IDENTITY(1,1)
    PRIMARY KEY,

    MaVi INT
    NOT NULL,

    MaDanhMuc INT
    NOT NULL,

    SoTien DECIMAL(18,2)
    NOT NULL,

    NgayGiaoDich DATETIME
    DEFAULT(GETDATE()),

    GhiChu NVARCHAR(255),

    CONSTRAINT FK_GD_VI
    FOREIGN KEY(MaVi)
    REFERENCES ViTien(MaVi)
    ON DELETE CASCADE,

    CONSTRAINT FK_GD_DM
    FOREIGN KEY(MaDanhMuc)
    REFERENCES DanhMuc(MaDanhMuc)
);

GO

ALTER TABLE GiaoDich
ADD CONSTRAINT CK_GD_SOTIEN
CHECK(SoTien>0);
GO

--------------------------------
-- NGAN SACH
--------------------------------

CREATE TABLE NganSach
(
    MaNganSach INT IDENTITY(1,1)
    PRIMARY KEY,

    MaDanhMuc INT
    NOT NULL,

    SoTienGioiHan DECIMAL(18,2)
    NOT NULL,

    Thang INT
    NOT NULL,

    Nam INT
    NOT NULL,

    CONSTRAINT FK_NS_DM
    FOREIGN KEY(MaDanhMuc)
    REFERENCES DanhMuc(MaDanhMuc)
);

GO

ALTER TABLE NganSach
ADD CONSTRAINT CK_NS_TIEN
CHECK(SoTienGioiHan>0);

ALTER TABLE NganSach
ADD CONSTRAINT CK_NS_THANG
CHECK(Thang BETWEEN 1 AND 12);

ALTER TABLE NganSach
ADD CONSTRAINT CK_NS_NAM
CHECK(Nam>=2020);

ALTER TABLE NganSach
ADD CONSTRAINT UQ_NS
UNIQUE(MaDanhMuc,Thang,Nam);

GO
--------------------------------
-- DU LIEU MAU
--------------------------------

INSERT INTO TaiKhoan
(TenDangNhap, MatKhau, HoTen, Email, VaiTro, TrangThai)
VALUES
('admin1','123',N'Quản trị viên 1','admin1@gmail.com','Admin',1),
('admin2','123',N'Quản trị viên 2','admin2@gmail.com','Admin',1),
('admin3','123',N'Quản trị viên 3','admin3@gmail.com','Admin',1),
('user1','123',N'Nguyễn Văn A','user1@gmail.com','User',1);
GO

INSERT INTO DanhMuc
(TenDanhMuc, LoaiDanhMuc)
VALUES
(N'Lương','Thu'),
(N'Thưởng','Thu'),
(N'Ăn uống','Chi'),
(N'Di chuyển','Chi'),
(N'Mua sắm','Chi'),
(N'Hóa đơn','Chi'),
(N'Giải trí','Chi');
GO

INSERT INTO ViTien
(TenVi, SoDu, MaTaiKhoan)
VALUES
(N'Ví tiền mặt',5000000,4),
(N'MB Bank',10000000,4),
(N'Ví Admin',2000000,1);
GO

INSERT INTO GiaoDich
(MaVi, MaDanhMuc, SoTien, NgayGiaoDich, GhiChu)
VALUES
(1,1,12000000,GETDATE(),N'Lương tháng'),
(1,3,150000,GETDATE(),N'Ăn trưa'),
(2,4,50000,GETDATE(),N'Đổ xăng'),
(1,5,300000,GETDATE(),N'Mua quần áo'),
(2,6,400000,GETDATE(),N'Tiền điện'),
(1,7,200000,GETDATE(),N'Đi xem phim');
GO

INSERT INTO NganSach
(MaDanhMuc, SoTienGioiHan, Thang, Nam)
VALUES
(3,3000000,MONTH(GETDATE()),YEAR(GETDATE())),
(4,1000000,MONTH(GETDATE()),YEAR(GETDATE())),
(5,2000000,MONTH(GETDATE()),YEAR(GETDATE())),
(6,1500000,MONTH(GETDATE()),YEAR(GETDATE())),
(7,1000000,MONTH(GETDATE()),YEAR(GETDATE()));
GO

SELECT * FROM TaiKhoan;
SELECT * FROM DanhMuc;
SELECT * FROM ViTien;
SELECT * FROM GiaoDich;
SELECT * FROM NganSach;
GO