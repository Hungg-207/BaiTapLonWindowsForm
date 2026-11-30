create database NhanVien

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