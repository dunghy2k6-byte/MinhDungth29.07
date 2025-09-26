CREATE DATABASE QLBanHang;
GO

USE QLBanHang;
GO

-- Bảng khách hàng
CREATE TABLE KhachHang (
    MaKH NVARCHAR(10) PRIMARY KEY,
    TenKH NVARCHAR(50),
    DiaChi NVARCHAR(100),
    DienThoai NVARCHAR(15)
);

-- Bảng nhân viên
CREATE TABLE NhanVien (
    MaNV NVARCHAR(10) PRIMARY KEY,
    TenNV NVARCHAR(50)
);

-- Bảng hàng hóa
CREATE TABLE HangHoa (
    MaHang NVARCHAR(10) PRIMARY KEY,
    TenHang NVARCHAR(50),
    DonGia FLOAT
);

-- Bảng hóa đơn
CREATE TABLE HoaDon (
    MaHD NVARCHAR(10) PRIMARY KEY,
    NgayLap DATE,
    MaNV NVARCHAR(10),
    MaKH NVARCHAR(10),
    TongTien FLOAT,
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH)
);

-- Bảng chi tiết hóa đơn
CREATE TABLE ChiTietHD (
    MaHD NVARCHAR(10),
    MaHang NVARCHAR(10),
    SoLuong INT,
    GiamGia FLOAT,
    ThanhTien FLOAT,
    PRIMARY KEY (MaHD, MaHang),
    FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD),
    FOREIGN KEY (MaHang) REFERENCES HangHoa(MaHang)
);

-- Dữ liệu mẫu
INSERT INTO KhachHang VALUES 
('KH01', N'Nguyễn Văn A', N'Hà Nội', '0912345678'),
('KH02', N'Trần Thị B', N'Hồ Chí Minh', '0987654321');

INSERT INTO NhanVien VALUES 
('NV01', N'Nguyễn Văn Nhân'),
('NV02', N'Lê Thị Hoa');

INSERT INTO HangHoa VALUES 
('HH01', N'Điện thoại', 5000000),
('HH02', N'Máy tính bảng', 7000000),
('HH03', N'Laptop', 15000000);

INSERT INTO KhachHang (MaKH, TenKH, DiaChi, DienThoai)
VALUES ('KH03', N'Nguyễn Minh C', N'Hà Nội', '0990234898');

INSERT INTO NhanVien (MaNV, TenNV)
VALUES ('NV03', N'Hoàng Văn Thắng');
