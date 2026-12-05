create database QuanLy


CREATE TABLE NhanVien (
    MaNhanVien VARCHAR(20) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    GioiTinh NVARCHAR(10),
    NgaySinh DATE,
    DiaChi NVARCHAR(255),
    DienThoai VARCHAR(15),
    NgayVaoLam DATE,
    ChucVu NVARCHAR(50),
    TienLuong DECIMAL(18, 2) DEFAULT 0,
    TenDangNhap VARCHAR(50) UNIQUE NOT NULL,
    MatKhau VARCHAR(255) NOT NULL,
    QuyenHan NVARCHAR(50)
);
INSERT INTO NhanVien (
    MaNhanVien, HoTen, GioiTinh, NgaySinh, DiaChi, DienThoai,
    NgayVaoLam, ChucVu, TienLuong, TenDangNhap, MatKhau, QuyenHan
)
VALUES
('NV01', N'Nguyễn Minh Anh', N'Nữ', '1998-04-12', N'Hà Nội', '0912345671', '2023-01-10', N'Quản lý', 18000000, 'minhanh01', 'hashed_pass_01', N'Admin'),
('NV02', N'Trần Quốc Bảo', N'Nam', '1996-08-22', N'Hưng Yên', '0912345672', '2023-02-15', N'Nhân viên kinh doanh', 11000000, 'quocbao02', 'hashed_pass_02', N'User'),
('NV03', N'Lê Thu Thảo', N'Nữ', '2000-01-05', N'Hải Phòng', '0912345673', '2023-03-01', N'Kế toán', 13000000, 'thuthao03', 'hashed_pass_03', N'User'),
('NV04', N'Phạm Đức Huy', N'Nam', '1995-11-19', N'Hà Nội', '0912345674', '2022-06-20', N'Kỹ thuật viên', 14500000, 'duchuy04', 'hashed_pass_04', N'User'),
('NV05', N'Hoàng Khánh Linh', N'Nữ', '1999-07-30', N'Bắc Ninh', '0912345675', '2024-01-08', N'Nhân viên kinh doanh', 10500000, 'khanhlinh05', 'hashed_pass_05', N'User'),
('NV06', N'Đỗ Tuấn Kiệt', N'Nam', '1997-03-14', N'Hưng Yên', '0912345676', '2023-05-12', N'Kỹ thuật viên', 14000000, 'tuankiet06', 'hashed_pass_06', N'User'),
('NV07', N'Bùi Ngọc Mai', N'Nữ', '2001-09-02', N'Nam Định', '0912345677', '2024-04-01', N'Lễ tân', 9000000, 'ngocmai07', 'hashed_pass_07', N'User'),
('NV08', N'Vũ Hoàng Nam', N'Nam', '1994-12-25', N'Hà Nội', '0912345678', '2021-11-15', N'Trưởng phòng', 22000000, 'hoangnam08', 'hashed_pass_08', N'Manager'),
('NV09', N'Đặng Phương Vy', N'Nữ', '1998-06-18', N'Hải Dương', '0912345679', '2023-07-03', N'Nhân sự', 12500000, 'phuongvy09', 'hashed_pass_09', N'User'),
('NV10', N'Ngô Gia Huy', N'Nam', '2000-10-11', N'Thái Bình', '0912345680', '2024-02-19', N'Nhân viên kho', 9500000, 'giahuy10', 'hashed_pass_10', N'User'),
('NV11', N'Dương Mỹ Duyên', N'Nữ', '1997-02-27', N'Hà Nội', '0912345681', '2023-09-11', N'Kế toán', 13500000, 'myduyen11', 'hashed_pass_11', N'User'),
('NV12', N'Lý Minh Khôi', N'Nam', '1999-05-09', N'Hưng Yên', '0912345682', '2024-03-18', N'Nhân viên kinh doanh', 10000000, 'minhkhoi12', 'hashed_pass_12', N'User'),
('NV13', N'Phan Thanh Tâm', N'Nữ', '1996-10-03', N'Bắc Giang', '0912345683', '2022-08-22', N'Trưởng nhóm', 16000000, 'thanhtam13', 'hashed_pass_13', N'Manager'),
('NV14', N'Trịnh Văn Long', N'Nam', '1993-07-16', N'Hà Nội', '0912345684', '2021-04-05', N'Quản lý', 23000000, 'vanlong14', 'hashed_pass_14', N'Admin'),
('NV15', N'Đinh Thùy Trang', N'Nữ', '2001-12-08', N'Ninh Bình', '0912345685', '2024-06-10', N'Chăm sóc khách hàng', 9500000, 'thuytrang15', 'hashed_pass_15', N'User'),
('NV16', N'Hồ Quang Vinh', N'Nam', '1998-09-21', N'Hải Phòng', '0912345686', '2023-10-02', N'Kỹ thuật viên', 13800000, 'quangvinh16', 'hashed_pass_16', N'User'),
('NV17', N'Mai Lan Phương', N'Nữ', '1995-03-29', N'Hà Nội', '0912345687', '2022-01-17', N'Kế toán trưởng', 19500000, 'lanphuong17', 'hashed_pass_17', N'Manager'),
('NV18', N'Tô Nhật Minh', N'Nam', '2000-08-14', N'Hưng Yên', '0912345688', '2024-05-06', N'Nhân viên kho', 9200000, 'nhatminh18', 'hashed_pass_18', N'User'),
('NV19', N'Châu Ánh Hồng', N'Nữ', '1999-11-23', N'Hà Nam', '0912345689', '2023-12-01', N'Chăm sóc khách hàng', 10200000, 'anhhong19', 'hashed_pass_19', N'User'),
('NV20', N'Lưu Bảo Châu', N'Nam', '1997-01-19', 'Hà Nội', '0912345690', '2023-04-24', N'Nhân viên kinh doanh', 11500000, 'baochau20', 'hashed_pass_20', N'User');

CREATE TABLE KhachHang (
    MaKhachHang VARCHAR(20) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    GioiTinh NVARCHAR(10),
    NgaySinh DATE,
    DiaChi NVARCHAR(255),
    DienThoai VARCHAR(15),
    CapBac NVARCHAR(50),
    TenDangNhap VARCHAR(50) UNIQUE NOT NULL,
    MatKhau VARCHAR(255) NOT NULL
);

INSERT INTO KhachHang (
    MaKhachHang, HoTen, GioiTinh, NgaySinh, DiaChi,
    DienThoai, CapBac, TenDangNhap, MatKhau
)
VALUES
('KH01', N'Nguyễn Văn An', N'Nam', '1990-05-14', N'Hà Nội', '0981112201', N'VIP', 'vanan01', 'pass_kh_01'),
('KH02', N'Trần Thị Bích', N'Nữ', '1995-08-20', N'Hưng Yên', '0981112202', N'Thân thiết', 'thibich02', 'pass_kh_02'),
('KH03', N'Lê Hoàng Cường', N'Nam', '1988-11-03', N'Hải Phòng', '0981112203', N'VIP', 'hoangcuong03', 'pass_kh_03'),
('KH04', N'Phạm Minh Dung', N'Nữ', '1999-02-17', N'Bắc Ninh', '0981112204', N'Mới', 'minhdung04', 'pass_kh_04'),
('KH05', N'Hoàng Gia Đại', N'Nam', '1992-07-29', N'Hà Nội', '0981112205', N'Thân thiết', 'giadai05', 'pass_kh_05'),
('KH06', N'Đỗ Thanh Hà', N'Nữ', '1997-04-11', N'Hải Dương', '0981112206', N'Thường', 'thanhha06', 'pass_kh_06'),
('KH07', N'Bùi Quang Hải', N'Nam', '1994-12-08', N'Nam Định', '0981112207', N'VIP', 'quanghai07', 'pass_kh_07'),
('KH08', N'Vũ Mai Hương', N'Nữ', '2001-06-25', N'Hưng Yên', '0981112208', N'Mới', 'maihuong08', 'pass_kh_08'),
('KH09', N'Đặng Trung Kiên', N'Nam', '1985-09-19', N'Hà Nội', '0981112209', N'Kim cương', 'trungkien09', 'pass_kh_09'),
('KH10', N'Ngô Phương Lan', N'Nữ', '1996-01-30', N'Thái Bình', '0981112210', N'Thân thiết', 'phuonglan10', 'pass_kh_10'),
('KH11', N'Dương Tuấn Minh', N'Nam', '1993-10-12', N'Bắc Giang', '0981112211', N'Thường', 'tuanminh11', 'pass_kh_11'),
('KH12', N'Lý Ngọc Nga', N'Nữ', '1998-03-07', N'Hà Nội', '0981112212', N'Thân thiết', 'ngocnga12', 'pass_kh_12'),
('KH13', N'Phan Đức Phúc', N'Nam', '1991-07-15', N'Ninh Bình', '0981112213', N'VIP', 'ducphuc13', 'pass_kh_13'),
('KH14', N'Trịnh Thu Quyên', N'Nữ', '2000-11-28', N'Hà Nam', '0981112214', N'Mới', 'thuquyen14', 'pass_kh_14'),
('KH15', N'Đinh Công Sơn', N'Nam', '1987-04-04', N'Hà Nội', '0981112215', N'Kim cương', 'congson15', 'pass_kh_15'),
('KH16', N'Hồ Kiều Trang', N'Nữ', '1995-12-16', N'Hải Phòng', '0981112216', N'Thường', 'kieutrang16', 'pass_kh_16'),
('KH17', N'Mai Anh Tuấn', N'Nam', '1996-06-09', N'Hưng Yên', '0981112217', N'Thân thiết', 'anhtuan17', 'pass_kh_17'),
('KH18', N'Tô Cẩm Vân', N'Nữ', '1999-09-22', N'Bắc Ninh', '0981112218', N'Thường', 'camvan18', 'pass_kh_18'),
('KH19', N'Châu Minh Vũ', N'Nam', '1992-02-02', N'Hà Nội', '0981112219', N'VIP', 'minhvu19', 'pass_kh_19'),
('KH20', N'Lưu Hải Yến', N'Nữ', '1997-08-18', N'Hải Dương', '0981112220', N'Thân thiết', 'haiyen20', 'pass_kh_20');


CREATE TABLE NhaCungCap (
    MaNCC VARCHAR(20) PRIMARY KEY,
    TenNCC NVARCHAR(150) NOT NULL,
    DienThoai VARCHAR(15),
    DiaChi NVARCHAR(255)
);

CREATE TABLE HangHoa (
    MaHang VARCHAR(20) PRIMARY KEY,
    TenHang NVARCHAR(150) NOT NULL,
    NhomHang NVARCHAR(100) NOT NULL,
    DonViTinh NVARCHAR(30),
    GiaNhap DECIMAL(18, 2) NOT NULL DEFAULT 0,
    GiaBan DECIMAL(18, 2) NOT NULL DEFAULT 0,
    SoLuongTon INT NOT NULL DEFAULT 0,
    NguongSapHet INT NOT NULL DEFAULT 5
);

CREATE TABLE PhieuNhap (
    MaPhieuNhap VARCHAR(20) PRIMARY KEY,
    NgayNhap DATETIME NOT NULL DEFAULT GETDATE(),
    MaNCC VARCHAR(20) NOT NULL,
    MaNhanVien VARCHAR(20) NOT NULL,
    ChiPhiVanHanh DECIMAL(18, 2) NOT NULL DEFAULT 0,
    TongTienNhap DECIMAL(18, 2) NOT NULL DEFAULT 0,
    CONSTRAINT FK_PhieuNhap_NCC FOREIGN KEY (MaNCC) REFERENCES NhaCungCap(MaNCC),
    CONSTRAINT FK_PhieuNhap_NV FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)
);

CREATE TABLE ChiTietPhieuNhap (
    MaPhieuNhap VARCHAR(20) NOT NULL,
    MaHang VARCHAR(20) NOT NULL,
    SoLuong INT NOT NULL,
    DonGiaNhap DECIMAL(18, 2) NOT NULL,
    CONSTRAINT PK_ChiTietPhieuNhap PRIMARY KEY (MaPhieuNhap, MaHang),
    CONSTRAINT FK_CTPN_PhieuNhap FOREIGN KEY (MaPhieuNhap) REFERENCES PhieuNhap(MaPhieuNhap),
    CONSTRAINT FK_CTPN_HangHoa FOREIGN KEY (MaHang) REFERENCES HangHoa(MaHang)
);

CREATE TABLE HoaDon (
    MaHoaDon VARCHAR(20) PRIMARY KEY,
    NgayLap DATETIME NOT NULL DEFAULT GETDATE(),
    MaKhachHang VARCHAR(20) NOT NULL,
    MaNhanVien VARCHAR(20) NOT NULL,
    TrangThaiThanhToan NVARCHAR(50) NOT NULL DEFAULT N'Đã thanh toán',
    TongTien DECIMAL(18, 2) NOT NULL DEFAULT 0,
    CONSTRAINT FK_HoaDon_KhachHang FOREIGN KEY (MaKhachHang) REFERENCES KhachHang(MaKhachHang),
    CONSTRAINT FK_HoaDon_NhanVien FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)
);

CREATE TABLE ChiTietHoaDon (
    MaHoaDon VARCHAR(20) NOT NULL,
    MaHang VARCHAR(20) NOT NULL,
    SoLuong INT NOT NULL,
    DonGiaBan DECIMAL(18, 2) NOT NULL,
    CONSTRAINT PK_ChiTietHoaDon PRIMARY KEY (MaHoaDon, MaHang),
    CONSTRAINT FK_CTHD_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon),
    CONSTRAINT FK_CTHD_HangHoa FOREIGN KEY (MaHang) REFERENCES HangHoa(MaHang)
);

CREATE TABLE TraHang (
    MaTraHang VARCHAR(20) PRIMARY KEY,
    NgayTra DATETIME NOT NULL DEFAULT GETDATE(),
    MaHoaDon VARCHAR(20) NOT NULL,
    MaHang VARCHAR(20) NOT NULL,
    SoLuongTra INT NOT NULL,
    TienHoan DECIMAL(18, 2) NOT NULL DEFAULT 0,
    LyDo NVARCHAR(255),
    CONSTRAINT FK_TraHang_HoaDon FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon),
    CONSTRAINT FK_TraHang_HangHoa FOREIGN KEY (MaHang) REFERENCES HangHoa(MaHang)
);
USE QuanLy;
GO

-- Đảm bảo có sẵn tối thiểu 2 nhân viên và 2 khách hàng mẫu để gắn khóa ngoại
IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE MaNhanVien = 'NV01')
    INSERT INTO NhanVien (MaNhanVien, HoTen, GioiTinh, NgaySinh, DiaChi, DienThoai, NgayVaoLam, ChucVu, TienLuong, TenDangNhap, MatKhau, QuyenHan)
    VALUES ('NV01', N'Nguyễn Văn An', N'Nam', '1998-05-12', N'Hưng Yên', '0912345671', '2024-01-10', N'Nhân viên bán hàng', 9000000, 'nv01', '123456', N'Nhân viên');

IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE MaNhanVien = 'NV02')
    INSERT INTO NhanVien (MaNhanVien, HoTen, GioiTinh, NgaySinh, DiaChi, DienThoai, NgayVaoLam, ChucVu, TienLuong, TenDangNhap, MatKhau, QuyenHan)
    VALUES ('NV02', N'Trần Thị Bình', N'Nữ', '1999-08-20', N'Hà Nội', '0912345672', '2024-02-15', N'Quản lý kho', 12000000, 'nv02', '123456', N'Quản lý');

IF NOT EXISTS (SELECT 1 FROM KhachHang WHERE MaKhachHang = 'KH01')
    INSERT INTO KhachHang (MaKhachHang, HoTen, GioiTinh, NgaySinh, DiaChi, DienThoai, CapBac, TenDangNhap, MatKhau)
    VALUES ('KH01', N'Lê Minh Cường', N'Nam', '2000-03-10', N'Hưng Yên', '0987654321', N'Thường', 'kh01', '123456');

IF NOT EXISTS (SELECT 1 FROM KhachHang WHERE MaKhachHang = 'KH02')
    INSERT INTO KhachHang (MaKhachHang, HoTen, GioiTinh, NgaySinh, DiaChi, DienThoai, CapBac, TenDangNhap, MatKhau)
    VALUES ('KH02', N'Phạm Thu Dung', N'Nữ', '2001-11-25', N'Hải Dương', '0987654322', N'VIP', 'kh02', '123456');
GO

-- 1. INSERT 20 dòng NhaCungCap
INSERT INTO NhaCungCap (MaNCC, TenNCC, DienThoai, DiaChi) VALUES
('NCC01', N'Nhà Cung Cấp Hưng Yên 01', '0901000001', N'Hưng Yên'),
('NCC02', N'Nhà Cung Cấp Hà Nội 02', '0901000002', N'Hà Nội'),
('NCC03', N'Nhà Cung Cấp Hải Dương 03', '0901000003', N'Hải Dương'),
('NCC04', N'Nhà Cung Cấp Bắc Ninh 04', '0901000004', N'Bắc Ninh'),
('NCC05', N'Nhà Cung Cấp Hải Phòng 05', '0901000005', N'Hải Phòng'),
('NCC06', N'Nhà Cung Cấp Nam Định 06', '0901000006', N'Nam Định'),
('NCC07', N'Nhà Cung Cấp Thái Bình 07', '0901000007', N'Thái Bình'),
('NCC08', N'Nhà Cung Cấp Ninh Bình 08', '0901000008', N'Ninh Bình'),
('NCC09', N'Nhà Cung Cấp Hà Nam 09', '0901000009', N'Hà Nam'),
('NCC10', N'Nhà Cung Cấp Vĩnh Phúc 10', '0901000010', N'Vĩnh Phúc'),
('NCC11', N'Nhà Cung Cấp Bắc Giang 11', '0901000011', N'Bắc Giang'),
('NCC12', N'Nhà Cung Cấp Quảng Ninh 12', '0901000012', N'Quảng Ninh'),
('NCC13', N'Nhà Cung Cấp Thanh Hóa 13', '0901000013', N'Thanh Hóa'),
('NCC14', N'Nhà Cung Cấp Nghệ An 14', '0901000014', N'Nghệ An'),
('NCC15', N'Nhà Cung Cấp Đà Nẵng 15', '0901000015', N'Đà Nẵng'),
('NCC16', N'Nhà Cung Cấp Huế 16', '0901000016', N'Huế'),
('NCC17', N'Nhà Cung Cấp Bình Dương 17', '0901000017', N'Bình Dương'),
('NCC18', N'Nhà Cung Cấp Đồng Nai 18', '0901000018', N'Đồng Nai'),
('NCC19', N'Nhà Cung Cấp Cần Thơ 19', '0901000019', N'Cần Thơ'),
('NCC20', N'Nhà Cung Cấp TP.HCM 20', '0901000020', N'TP.HCM');
GO

-- 2. INSERT 20 dòng HangHoa
INSERT INTO HangHoa (MaHang, TenHang, NhomHang, DonViTinh, GiaNhap, GiaBan, SoLuongTon) VALUES
('HH01', N'Mặt hàng 01', N'Nhóm A', N'Cái', 100000, 150000, 25),
('HH02', N'Mặt hàng 02', N'Nhóm A', N'Cái', 120000, 180000, 18),
('HH03', N'Mặt hàng 03', N'Nhóm A', N'Bộ', 200000, 280000, 4),
('HH04', N'Mặt hàng 04', N'Nhóm A', N'Bộ', 250000, 350000, 0),
('HH05', N'Mặt hàng 05', N'Nhóm B', N'Hộp', 50000, 80000, 40),
('HH06', N'Mặt hàng 06', N'Nhóm B', N'Hộp', 65000, 95000, 3),
('HH07', N'Mặt hàng 07', N'Nhóm B', N'Hộp', 70000, 110000, 22),
('HH08', N'Mặt hàng 08', N'Nhóm B', N'Thùng', 300000, 420000, 12),
('HH09', N'Mặt hàng 09', N'Nhóm C', N'Cái', 150000, 220000, 2),
('HH10', N'Mặt hàng 10', N'Nhóm C', N'Cái', 180000, 260000, 0),
('HH11', N'Mặt hàng 11', N'Nhóm C', N'Bộ', 320000, 450000, 15),
('HH12', N'Mặt hàng 12', N'Nhóm C', N'Bộ', 350000, 490000, 19),
('HH13', N'Mặt hàng 13', N'Nhóm D', N'Chiếc', 400000, 550000, 8),
('HH14', N'Mặt hàng 14', N'Nhóm D', N'Chiếc', 450000, 620000, 5),
('HH15', N'Mặt hàng 15', N'Nhóm D', N'Chiếc', 500000, 680000, 14),
('HH16', N'Mặt hàng 16', N'Nhóm D', N'Chiếc', 550000, 750000, 11),
('HH17', N'Mặt hàng 17', N'Nhóm E', N'Gói', 30000, 50000, 60),
('HH18', N'Mặt hàng 18', N'Nhóm E', N'Gói', 35000, 55000, 1),
('HH19', N'Mặt hàng 19', N'Nhóm E', N'Gói', 40000, 65000, 28),
('HH20', N'Mặt hàng 20', N'Nhóm E', N'Gói', 45000, 70000, 32);
GO

-- 3. INSERT 20 dòng PhieuNhap
INSERT INTO PhieuNhap (MaPhieuNhap, NgayNhap, MaNCC, MaNhanVien, ChiPhiVanHanh, TongTienNhap) VALUES
('PN01', '2026-10-01', 'NCC01', 'NV02', 50000, 1000000),
('PN02', '2026-10-02', 'NCC02', 'NV02', 60000, 1200000),
('PN03', '2026-10-03', 'NCC03', 'NV02', 40000, 1000000),
('PN04', '2026-10-04', 'NCC04', 'NV02', 70000, 1250000),
('PN05', '2026-10-05', 'NCC05', 'NV02', 55000, 500000),
('PN06', '2026-10-06', 'NCC06', 'NV02', 45000, 650000),
('PN07', '2026-10-07', 'NCC07', 'NV02', 50000, 700000),
('PN08', '2026-10-08', 'NCC08', 'NV02', 80000, 1500000),
('PN09', '2026-10-09', 'NCC09', 'NV02', 60000, 750000),
('PN10', '2026-10-10', 'NCC10', 'NV02', 50000, 900000),
('PN11', '2026-10-11', 'NCC11', 'NV02', 75000, 1600000),
('PN12', '2026-10-12', 'NCC12', 'NV02', 65000, 1750000),
('PN13', '2026-10-13', 'NCC13', 'NV02', 90000, 2000000),
('PN14', '2026-10-14', 'NCC14', 'NV02', 85000, 2250000),
('PN15', '2026-10-15', 'NCC15', 'NV02', 95000, 2500000),
('PN16', '2026-10-16', 'NCC16', 'NV02', 100000, 2750000),
('PN17', '2026-10-17', 'NCC17', 'NV02', 35000, 300000),
('PN18', '2026-10-18', 'NCC18', 'NV02', 40000, 350000),
('PN19', '2026-10-19', 'NCC19', 'NV02', 45000, 400000),
('PN20', '2026-10-20', 'NCC20', 'NV02', 50000, 450000);
GO

-- 4. INSERT 20 dòng ChiTietPhieuNhap
INSERT INTO ChiTietPhieuNhap (MaPhieuNhap, MaHang, SoLuong, DonGiaNhap) VALUES
('PN01', 'HH01', 10, 100000),
('PN02', 'HH02', 10, 120000),
('PN03', 'HH03', 5, 200000),
('PN04', 'HH04', 5, 250000),
('PN05', 'HH05', 10, 50000),
('PN06', 'HH06', 10, 65000),
('PN07', 'HH07', 10, 70000),
('PN08', 'HH08', 5, 300000),
('PN09', 'HH09', 5, 150000),
('PN10', 'HH10', 5, 180000),
('PN11', 'HH11', 5, 320000),
('PN12', 'HH12', 5, 350000),
('PN13', 'HH13', 5, 400000),
('PN14', 'HH14', 5, 450000),
('PN15', 'HH15', 5, 500000),
('PN16', 'HH16', 5, 550000),
('PN17', 'HH17', 10, 30000),
('PN18', 'HH18', 10, 35000),
('PN19', 'HH19', 10, 40000),
('PN20', 'HH20', 10, 45000);
GO

-- 5. INSERT 20 dòng HoaDon
INSERT INTO HoaDon (MaHoaDon, NgayLap, MaKhachHang, MaNhanVien, TrangThaiThanhToan, TongTien) VALUES
('HD01', '2026-10-05', 'KH01', 'NV01', N'Đã thanh toán', 300000),
('HD02', '2026-10-06', 'KH02', 'NV01', N'Đã thanh toán', 360000),
('HD03', '2026-10-07', 'KH01', 'NV01', N'Đã thanh toán', 560000),
('HD04', '2026-10-08', 'KH02', 'NV02', N'Chờ thanh toán', 700000),
('HD05', '2026-10-09', 'KH01', 'NV01', N'Đã thanh toán', 240000),
('HD06', '2026-10-10', 'KH02', 'NV01', N'Đã trả hàng', 190000),
('HD07', '2026-10-11', 'KH01', 'NV02', N'Đã thanh toán', 330000),
('HD08', '2026-10-12', 'KH02', 'NV01', N'Đã thanh toán', 840000),
('HD09', '2026-10-13', 'KH01', 'NV01', N'Đã thanh toán', 440000),
('HD10', '2026-10-14', 'KH02', 'NV02', N'Chờ thanh toán', 520000),
('HD11', '2026-10-15', 'KH01', 'NV01', N'Đã thanh toán', 900000),
('HD12', '2026-10-16', 'KH02', 'NV01', N'Đã thanh toán', 980000),
('HD13', '2026-10-17', 'KH01', 'NV02', N'Đã thanh toán', 1100000),
('HD14', '2026-10-18', 'KH02', 'NV01', N'Đã thanh toán', 1240000),
('HD15', '2026-10-19', 'KH01', 'NV01', N'Đã thanh toán', 1360000),
('HD16', '2026-10-20', 'KH02', 'NV02', N'Đã thanh toán', 1500000),
('HD17', '2026-10-21', 'KH01', 'NV01', N'Đã thanh toán', 150000),
('HD18', '2026-10-22', 'KH02', 'NV01', N'Đã thanh toán', 165000),
('HD19', '2026-10-23', 'KH01', 'NV02', N'Đã thanh toán', 195000),
('HD20', '2026-10-24', 'KH02', 'NV01', N'Đã thanh toán', 210000);
GO

-- 6. INSERT 20 dòng ChiTietHoaDon
INSERT INTO ChiTietHoaDon (MaHoaDon, MaHang, SoLuong, DonGiaBan) VALUES
('HD01', 'HH01', 2, 150000),
('HD02', 'HH02', 2, 180000),
('HD03', 'HH03', 2, 280000),
('HD04', 'HH04', 2, 350000),
('HD05', 'HH05', 3, 80000),
('HD06', 'HH06', 2, 95000),
('HD07', 'HH07', 3, 110000),
('HD08', 'HH08', 2, 420000),
('HD09', 'HH09', 2, 220000),
('HD10', 'HH10', 2, 260000),
('HD11', 'HH11', 2, 450000),
('HD12', 'HH12', 2, 490000),
('HD13', 'HH13', 2, 550000),
('HD14', 'HH14', 2, 620000),
('HD15', 'HH15', 2, 680000),
('HD16', 'HH16', 2, 750000),
('HD17', 'HH17', 3, 50000),
('HD18', 'HH18', 3, 55000),
('HD19', 'HH19', 3, 65000),
('HD20', 'HH20', 3, 70000);
GO


--QUAN LY O TO
CREATE TABLE ChiNhanh
(
    MaChiNhanh VARCHAR(10) PRIMARY KEY,
    TenChiNhanh NVARCHAR(100) NOT NULL,
    DiaChi NVARCHAR(200)
);
GO

INSERT INTO ChiNhanh
VALUES
('CN01', N'Chi nhánh Hà Nội', N'Hà Nội'),
('CN02', N'Chi nhánh TP HCM', N'TP Hồ Chí Minh');
GO

CREATE TABLE Oto
(
    MaOto VARCHAR(10) NOT NULL,
    TenOto NVARCHAR(100) NOT NULL,
    LoaiOto NVARCHAR(50) NOT NULL,
    HangSX NVARCHAR(50) NOT NULL,

    NamSX INT CHECK (NamSX >= 1900),

    XuatXu NVARCHAR(50),
    MauSac NVARCHAR(30) NOT NULL,

    GiaNhap DECIMAL(18,2) NOT NULL
        CHECK (GiaNhap > 0),

    GiaBan DECIMAL(18,2) NOT NULL
        CHECK (GiaBan > 0),

    SoLuong INT NOT NULL DEFAULT 0
        CHECK (SoLuong >= 0),

    NhaCungCap NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(500),
    HinhAnh NVARCHAR(500),

    MaChiNhanh VARCHAR(10) NOT NULL,

    CONSTRAINT PK_Oto
        PRIMARY KEY (MaOto, MaChiNhanh),

    CONSTRAINT FK_Oto_ChiNhanh
        FOREIGN KEY (MaChiNhanh)
        REFERENCES ChiNhanh(MaChiNhanh)
);
GO

INSERT INTO Oto
(
    MaOto, TenOto, LoaiOto, HangSX,
    NamSX, XuatXu, MauSac,
    GiaNhap, GiaBan, SoLuong,
    NhaCungCap, MoTa, HinhAnh, MaChiNhanh
)
VALUES
(
    'OT001', N'Toyota Camry', N'Sedan', N'Toyota',
    2026, N'Nhật Bản', N'Trắng',
    1000000000, 1220000000, 5,
    N'Toyota Việt Nam', N'Xe sedan 5 chỗ',
    NULL, 'CN01'
),
(
    'OT002', N'Ford Ranger', N'Pickup', N'Ford',
    2026, N'Thái Lan', N'Đen',
    700000000, 850000000, 8,
    N'Ford Việt Nam', N'Xe bán tải',
    NULL, 'CN01'
),
(
    'OT003', N'Hyundai Tucson', N'SUV', N'Hyundai',
    2026, N'Hàn Quốc', N'Xám',
    800000000, 920000000, 4,
    N'Hyundai Thành Công', N'Xe SUV 5 chỗ',
    NULL, 'CN01'
),
(
    'OT001', N'Toyota Camry', N'Sedan', N'Toyota',
    2026, N'Nhật Bản', N'Trắng',
    1000000000, 1220000000, 8,
    N'Toyota Việt Nam', N'Xe sedan 5 chỗ',
    NULL, 'CN02'
),
(
    'OT004', N'Honda City', N'Sedan', N'Honda',
    2026, N'Thái Lan', N'Đỏ',
    450000000, 560000000, 6,
    N'Honda Việt Nam', N'Xe sedan 5 chỗ',
    NULL, 'CN02'
),
(
    'OT005', N'VinFast VF 8', N'SUV', N'VinFast',
    2026, N'Việt Nam', N'Xanh dương',
    900000000, 1050000000, 3,
    N'VinFast', N'Xe ô tô điện',
    NULL, 'CN02'
);
GO

SELECT * FROM Oto;





INSERT INTO Oto
(
    MaOto, TenOto, LoaiOto, HangSX,
    NamSX, XuatXu, MauSac,
    GiaNhap, GiaBan, SoLuong,
    NhaCungCap, MoTa, HinhAnh, MaChiNhanh
)
VALUES

-- CHI NHANH HA NOI

('OT006', N'Mazda CX-5', N'SUV', N'Mazda',
2025, N'Nhật Bản', N'Đỏ',
700000000, 850000000, 7,
N'THACO Auto', N'Xe SUV 5 chỗ', NULL, 'CN01'),

('OT007', N'Kia Carnival', N'MPV', N'Kia',
2026, N'Hàn Quốc', N'Đen',
1100000000, 1350000000, 4,
N'THACO Auto', N'Xe đa dụng gia đình', NULL, 'CN01'),

('OT008', N'Toyota Vios', N'Sedan', N'Toyota',
2025, N'Việt Nam', N'Bạc',
400000000, 490000000, 12,
N'Toyota Việt Nam', N'Xe sedan phổ thông', NULL, 'CN01'),

('OT009', N'Ford Everest', N'SUV', N'Ford',
2026, N'Thái Lan', N'Trắng',
1150000000, 1390000000, 5,
N'Ford Việt Nam', N'Xe SUV 7 chỗ', NULL, 'CN01'),

('OT010', N'Hyundai Grand i10', N'Hatchback', N'Hyundai',
2025, N'Việt Nam', N'Xanh dương',
300000000, 380000000, 10,
N'Hyundai Thành Công', N'Xe đô thị cỡ nhỏ', NULL, 'CN01'),

('OT011', N'Toyota Fortuner', N'SUV', N'Toyota',
2026, N'Indonesia', N'Đen',
950000000, 1150000000, 6,
N'Toyota Việt Nam', N'Xe SUV 7 chỗ', NULL, 'CN01'),

('OT012', N'Honda CR-V', N'SUV', N'Honda',
2026, N'Thái Lan', N'Trắng',
950000000, 1180000000, 5,
N'Honda Việt Nam', N'Xe SUV gia đình', NULL, 'CN01'),

-- CHI NHANH TP HCM

('OT013', N'Mazda 3', N'Sedan', N'Mazda',
2025, N'Nhật Bản', N'Đỏ',
550000000, 680000000, 8,
N'THACO Auto', N'Xe sedan 5 chỗ', NULL, 'CN02'),

('OT014', N'Kia Morning', N'Hatchback', N'Kia',
2025, N'Việt Nam', N'Vàng',
290000000, 360000000, 9,
N'THACO Auto', N'Xe đô thị 5 chỗ', NULL, 'CN02'),

('OT015', N'VinFast VF 9', N'SUV', N'VinFast',
2026, N'Việt Nam', N'Đen',
1250000000, 1500000000, 4,
N'VinFast', N'Xe SUV điện cao cấp', NULL, 'CN02'),

('OT016', N'Hyundai Santa Fe', N'SUV', N'Hyundai',
2026, N'Hàn Quốc', N'Xám',
1000000000, 1250000000, 6,
N'Hyundai Thành Công', N'Xe SUV gia đình', NULL, 'CN02'),

('OT017', N'Toyota Corolla Cross', N'Crossover', N'Toyota',
2025, N'Thái Lan', N'Trắng',
700000000, 850000000, 7,
N'Toyota Việt Nam', N'Xe crossover 5 chỗ', NULL, 'CN02'),

('OT018', N'Ford Territory', N'SUV', N'Ford',
2026, N'Việt Nam', N'Xanh dương',
650000000, 800000000, 8,
N'Ford Việt Nam', N'Xe SUV 5 chỗ', NULL, 'CN02'),

('OT019', N'Kia K3', N'Sedan', N'Kia',
2025, N'Việt Nam', N'Bạc',
480000000, 600000000, 10,
N'THACO Auto', N'Xe sedan 5 chỗ', NULL, 'CN02');

GO

SELECT * FROM Oto

ALTER TABLE Oto
DROP COLUMN MoTa;
GO

SELECT
    Oto.MaOto,
    Oto.TenOto,
    Oto.LoaiOto,
    Oto.HangSX,
    Oto.NamSX,
    Oto.XuatXu,
    Oto.MauSac,
    Oto.GiaNhap,
    Oto.GiaBan,
    Oto.SoLuong,
    Oto.NhaCungCap,
    ChiNhanh.TenChiNhanh AS ChiNhanh,
    Oto.HinhAnh
FROM Oto
INNER JOIN ChiNhanh
ON Oto.MaChiNhanh = ChiNhanh.MaChiNhanh;