 CREATE DATABASE QuanLyNhanSu
 USE QuanLyNhanSu
-- PHÒNG BAN
CREATE TABLE PhongBan (
    MaPhongBan VARCHAR(10) PRIMARY KEY NOT NULL,
    TenPhongBan NVARCHAR(50) NOT NULL,
    MaTruongPhong VARCHAR(10) NULL
);
GO

INSERT INTO PhongBan (MaPhongBan, TenPhongBan) VALUES 
('PB01', N'Phòng hành chính'),
('PB02', N'Phòng nhân sự'),
('PB03', N'Phòng tài chính - kế toán'),
('PB04', N'Phòng Marketing'),
('PB05', N'Phòng Kinh doanh'),
('PB06', N'Phòng kỹ thuật');

GO

-- TRÌNH ĐỘ
CREATE TABLE TrinhDo (
    MaTrinhDo VARCHAR(10) PRIMARY KEY NOT NULL,
    TenTrinhDo NVARCHAR(50) NOT NULL
);
GO

INSERT INTO TrinhDo VALUES
('TD01', N'Cao đẳng'),
('TD02', N'Cử nhân'),
('TD03', N'Thạc sĩ'),
('TD04', N'Tiến sĩ'),
('TD05', N'Giáo sư');
GO

-- NHÂN VIÊN
CREATE TABLE NhanVien (
    MaNV VARCHAR(10) PRIMARY KEY NOT NULL,
    HoTen NVARCHAR(50) NOT NULL,
    GioiTinh BIT NOT NULL,        -- 1 = Nam, 0 = Nữ
    NgaySinh DATE NOT NULL,
    SDT VARCHAR(15) UNIQUE NOT NULL,
    CCCD VARCHAR(12) UNIQUE NOT NULL,
    DiaChi NVARCHAR(100),
    Email VARCHAR(50) UNIQUE NOT NULL,
    TrangThai NVARCHAR(20) DEFAULT N'Đang làm việc',
    MaPhongBan VARCHAR(10),
    MaTrinhDo VARCHAR(10),
    ChucVu NVARCHAR(50),
    SoBaoHiemXaHoi VARCHAR(25),
    MucDong DECIMAL(18,2) DEFAULT 0,
    SoTaiKhoan VARCHAR(25),
    FOREIGN KEY (MaPhongBan) REFERENCES PhongBan(MaPhongBan),
    FOREIGN KEY (MaTrinhDo) REFERENCES TrinhDo(MaTrinhDo)
);
GO

ALTER TABLE PhongBan
ADD CONSTRAINT FK_PhongBan_NhanVien
FOREIGN KEY (MaTruongPhong) REFERENCES NhanVien(MaNV);
GO

-- HỢP ĐỒNG
CREATE TABLE HopDong (
    MaHopDong VARCHAR(50) PRIMARY KEY NOT NULL,
    ThoiHan NVARCHAR(50),
    NgayBatDau DATE NOT NULL,
    NgayKetThuc DATE NOT NULL,
    NoiDung NVARCHAR(300),
    LanKi INT DEFAULT 1,
    HeSoLuong FLOAT CHECK (HeSoLuong >= 0) NOT NULL,
    MaNV VARCHAR(10),
    LuongCoBan DECIMAL(18,2) NOT NULL CHECK (LuongCoBan >= 0),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO




-- LOẠI CÔNG
CREATE TABLE LoaiCong (
    MaLoaiCong VARCHAR(10) PRIMARY KEY NOT NULL,
    TenLoaiCong NVARCHAR(50) NOT NULL,
    HeSo FLOAT DEFAULT 1 CHECK (HeSo >= 0)
);
GO
insert into LoaiCong
values('LC01', N'Ngày thường', 1),
	('LC02', N'Chủ nhật', 1.3),
	('LC03', N'Ngày lễ', 1.7);


-- PHỤ CẤP
CREATE TABLE PhuCap (
    MaPhuCap VARCHAR(10) PRIMARY KEY NOT NULL,
    TenPhuCap NVARCHAR(50),
    TienPhuCap DECIMAL(18,2) CHECK (TienPhuCap >= 0)
);
GO
insert into PhuCap values
('PC01', N'Phụ cấp xăng xe', 500000),
('PC02', N'Phụ cấp trách nhiệm', 1000000),
('PC03', N'Phụ cấp công tác', 3000000);


-- KHEN THƯỞNG
CREATE TABLE KhenThuong (
    MaKhenThuong VARCHAR(10) PRIMARY KEY NOT NULL,
    NoiDung NVARCHAR(300),
    TienKhenThuong DECIMAL(18,2) CHECK (TienKhenThuong >= 0)
);
GO

-- KỶ LUẬT
CREATE TABLE KiLuat (
    MaKiLuat VARCHAR(10) PRIMARY KEY NOT NULL,
    NoiDung NVARCHAR(300),
    TienPhat DECIMAL(18,2) CHECK (TienPhat >= 0)
);
GO
insert into KiLuat values
('KL01', N'Đi làm muộn', 100000);

INSERT INTO KiLuat VALUES
('KL02', N'Về sớm không lý do', 100000),
('KL03', N'Nghỉ không phép', 300000),
('KL04', N'Không chấm công / quên chấm công', 50000),
('KL05', N'Không mặc đồng phục', 50000),
('KL06', N'Không đeo thẻ nhân viên', 50000),
('KL07', N'Sử dụng điện thoại trong giờ làm', 80000),
('KL08', N'Hút thuốc sai quy định', 100000),
('KL09', N'Không hoàn thành công việc được giao', 200000),
('KL10', N'Gây thất thoát tài sản', 1000000),
('KL11', N'Làm việc riêng trong giờ làm', 50000),
('KL12', N'Chậm tiến độ dự án', 150000);


-- TÀI KHOẢN
CREATE TABLE TaiKhoan (
    MaNguoiDung VARCHAR(10) PRIMARY KEY,
    TenDangNhap VARCHAR(30) UNIQUE NOT NULL,
    MatKhau VARCHAR(50) NOT NULL,
    MaNV VARCHAR(10) NOT NULL,
    VaiTro NVARCHAR(20) NOT NULL,
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO
INSERT INTO NhanVien (
    MaNV, HoTen, GioiTinh, NgaySinh, SDT, CCCD, DiaChi,
    Email, TrangThai, MaPhongBan, MaTrinhDo, ChucVu,
    SoBaoHiemXaHoi, MucDong, SoTaiKhoan
)
VALUES
-- Nhân viên 1 (dành cho admin)
('NV0001', N'Nguyễn Văn A', 1, '1990-05-10', '0901234567', '123456789012',
 N'Hà Nội', 'vana@example.com', N'Đang làm việc',
 null , 'TD03', N'Quản trị viên',
 '029389448950', 0, '2395115063'),

-- Nhân viên 2 (dành cho staff)
('NV0002', N'Trần Thị B', 0, '1995-08-20', '0912345678', '987654321098',
 N'Hồ Chí Minh', 'thib@example.com', N'Đang làm việc',
 'PB03', 'TD02', N'Nhân viên',
 '099204003950', 1000000, '1209338921'),

 --NV3
('NV0003', N'Lê Văn C', 1, '1999-08-20', '0912987678', '987234321098',
 N'Hà Nội', 'vanC@example.com', N'Đang làm việc',
 'PB06', 'TD02', N'Nhân viên',
 '09293933040', 800000, '7829330482');
go
INSERT INTO NhanVien (
    MaNV, HoTen, GioiTinh, NgaySinh, SDT, CCCD, DiaChi,
    Email, TrangThai, MaPhongBan, MaTrinhDo, ChucVu,
    SoBaoHiemXaHoi, MucDong, SoTaiKhoan
)
VALUES
-- Nhân viên 4
('NV0004', N'Phạm Thị D', 0, '1998-03-15', '0908877665', '456789123456',
 N'Đà Nẵng', 'thid@example.com', N'Đang làm việc',
 'PB02', 'TD02', N'Nhân viên',
 '033929483920', 900000, '1029384756'),

-- Nhân viên 5
('NV0005', N'Võ Minh E', 1, '1992-11-02', '0905566778', '654321987654',
 N'Hải Phòng', 'minhe@example.com', N'Đang làm việc',
 'PB01', 'TD03', N'Trưởng phòng',
 '044839203940', 1200000, '5647382910');


INSERT INTO TaiKhoan VALUES 
('TK0001', 'admin', '123', 'NV0001', N'Quản trị viên'),
('TK0002', 'staff', '123', 'NV0002', N'Người dùng'),
('TK0003', 'levanc', '123', 'NV0003', N'Người dùng');
go
INSERT INTO TaiKhoan VALUES 
('TK0004', 'thid', '123', 'NV0004', N'Người dùng'),
('TK0005', 'minhe', '123', 'NV0005', N'Người dùng');

GO

INSERT INTO HopDong ( MaHopDong, ThoiHan, NgayBatDau, NgayKetThuc, NoiDung, LanKi, HeSoLuong, MaNV, LuongCoBan)
VALUES (
    'HD00022424', N'12 tháng', '2024-01-01', '2024-12-31',
    N'Hợp đồng lao động thời hạn 12 tháng cho vị trí Nhân viên Marketing.',
    1, 2, 'NV0002', 700000);
go
INSERT INTO HopDong ( MaHopDong, ThoiHan, NgayBatDau, NgayKetThuc, NoiDung, LanKi, HeSoLuong, MaNV, LuongCoBan)
VALUES
('HD0003', N'24 tháng', '2024-01-01', '2025-12-31',
 N'Hợp đồng lao động thời hạn 24 tháng cho nhân viên Lê Văn C.',
 1, 2.4, 'NV0003', 7000000);
 go
 INSERT INTO HopDong (
    MaHopDong, ThoiHan, NgayBatDau, NgayKetThuc,
    NoiDung, LanKi, HeSoLuong, MaNV, LuongCoBan
)
VALUES (
    'HD00042025X1', N'12 tháng', '2025-01-01', '2025-12-31',
    N'Hợp đồng lao động 12 tháng cho nhân viên Phạm Thị D.',
    1, 2.0, 'NV0004', 8500000
);
go
INSERT INTO HopDong (
    MaHopDong, ThoiHan, NgayBatDau, NgayKetThuc,
    NoiDung, LanKi, HeSoLuong, MaNV, LuongCoBan
)
VALUES (
    'HD00052025Z9', N'36 tháng', '2025-01-01', '2027-12-31',
    N'Hợp đồng lao động 36 tháng cho Trưởng phòng Võ Minh E.',
    1, 3.2, 'NV0005', 15000000
);
go


-- BẢNG LƯƠNG
CREATE TABLE BangLuong (
    MaBangLuong VARCHAR(10) PRIMARY KEY,
    MaNV VARCHAR(10) NOT NULL,
    Thang INT CHECK (Thang BETWEEN 1 AND 12),
    Nam INT CHECK (Nam >= 2000),
    SoNgayCong FLOAT DEFAULT 0,
    SoGioTangCa FLOAT DEFAULT 0,
    TongPhuCap DECIMAL(18,2) DEFAULT 0,
    TongThuong DECIMAL(18,2) DEFAULT 0,
    TongPhat DECIMAL(18,2) DEFAULT 0,
    LuongCoBan DECIMAL(18,2),
    HeSoLuong FLOAT DEFAULT 1,
    LuongThucLinh DECIMAL(18,2),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO


-- LOẠI CÔNG - NHÂN VIÊN
CREATE TABLE LoaiCong_NhanVien (
    MaLoaiCong VARCHAR(10),
    MaNV VARCHAR(10),
    NgayLam DATE,
    GioVao TIME,
    GioRa TIME,
    PRIMARY KEY (MaLoaiCong, MaNV, NgayLam),
    FOREIGN KEY (MaLoaiCong) REFERENCES LoaiCong(MaLoaiCong),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO
INSERT INTO LoaiCong_NhanVien (MaLoaiCong, MaNV, NgayLam, GioVao, GioRa)
VALUES
('LC01', 'NV0002', '2024-11-01', '08:00', '17:00'),
('LC01', 'NV0002', '2024-11-02', '08:10', '17:05'),
('LC02', 'NV0002', '2024-11-03', '08:30', '16:00'),
('LC01', 'NV0002', '2024-11-04', '08:05', '17:02'),
('LC01', 'NV0002', '2024-11-05', '08:00', '17:10'),
('LC02', 'NV0002', '2024-11-06', '08:20', '16:45'),
('LC01', 'NV0002', '2024-11-07', '08:02', '17:03'),
('LC01', 'NV0002', '2024-11-08', '08:00', '17:00'),
('LC02', 'NV0002', '2024-11-09', '08:15', '16:50'),
('LC01', 'NV0002', '2024-11-11', '08:03', '17:05'),
('LC01', 'NV0002', '2024-11-12', '08:00', '17:00'),
('LC02', 'NV0002', '2024-11-13', '08:25', '16:40'),
('LC01', 'NV0002', '2024-11-14', '08:07', '17:08'),
('LC01', 'NV0002', '2024-11-15', '08:00', '17:00'),
('LC01', 'NV0002', '2024-11-16', '08:02', '17:10'),
('LC01', 'NV0002', '2024-11-18', '08:00', '17:00'),
('LC02', 'NV0002', '2024-11-19', '08:30', '16:30'),
('LC01', 'NV0002', '2024-11-20', '08:01', '17:04'),
('LC01', 'NV0002', '2024-11-21', '08:00', '17:03'),
('LC01', 'NV0002', '2024-11-22', '08:03', '17:00'),
('LC02', 'NV0002', '2024-11-23', '08:20', '16:40'),
('LC01', 'NV0002', '2024-11-25', '08:00', '17:05'),
('LC01', 'NV0002', '2024-11-26', '08:04', '17:00'),
('LC02', 'NV0002', '2024-11-27', '08:25', '16:50'),
('LC01', 'NV0002', '2024-11-28', '08:00', '17:00'),
('LC01', 'NV0002', '2024-11-29', '08:06', '17:10'),
('LC01', 'NV0002', '2024-11-30', '08:00', '17:02');
go
INSERT INTO LoaiCong_NhanVien (MaLoaiCong, MaNV, NgayLam, GioVao, GioRa)
VALUES
('LC01','NV0003','2024-12-02','07:55','17:00'),
('LC01','NV0003','2024-12-03','08:00','17:08'),
('LC02','NV0003','2024-12-04','08:25','16:50'),
('LC01','NV0003','2024-12-05','07:59','17:05'),
('LC01','NV0003','2024-12-06','08:00','17:00'),
('LC01','NV0003','2024-12-07','07:56','17:02'),
('LC01','NV0003','2024-12-09','07:55','17:06'),
('LC02','NV0003','2024-12-10','08:22','16:45'),
('LC01','NV0003','2024-12-11','07:58','17:04'),
('LC01','NV0003','2024-12-12','08:00','17:00'),
('LC02','NV0003','2024-12-13','08:30','16:40'),
('LC01','NV0003','2024-12-14','07:55','17:10'),
('LC01','NV0003','2024-12-16','08:00','17:00'),
('LC01','NV0003','2024-12-17','07:59','17:03'),
('LC02','NV0003','2024-12-18','08:28','16:55'),
('LC01','NV0003','2024-12-19','08:00','17:02'),
('LC01','NV0003','2024-12-20','07:55','17:06'),
('LC01','NV0003','2024-12-21','08:00','17:00'),
('LC01','NV0003','2024-12-23','07:55','17:05'),
('LC01','NV0003','2024-12-24','08:00','17:00'),
('LC02','NV0003','2024-12-25','08:20','16:40'),
('LC01','NV0003','2024-12-26','07:58','17:02'),
('LC01','NV0003','2024-12-27','08:01','17:05'),
('LC01','NV0003','2024-12-28','07:55','17:08'),
('LC01','NV0003','2024-12-30','08:00','17:00'),
('LC01','NV0003','2024-12-31','07:57','17:10');
go

INSERT INTO LoaiCong_NhanVien (MaLoaiCong, MaNV, NgayLam, GioVao, GioRa)
VALUES
('LC01', 'NV0004', '2024-11-01', '08:00', '17:00'),
('LC01', 'NV0004', '2024-11-02', '08:03', '17:05'),
('LC02', 'NV0004', '2024-11-03', '08:20', '16:40'),
('LC01', 'NV0004', '2024-11-04', '08:02', '17:03'),
('LC01', 'NV0004', '2024-11-05', '08:00', '17:10'),
('LC02', 'NV0004', '2024-11-06', '08:25', '16:45'),
('LC01', 'NV0004', '2024-11-07', '08:01', '17:04'),
('LC01', 'NV0004', '2024-11-08', '08:00', '17:00'),
('LC02', 'NV0004', '2024-11-09', '08:15', '16:50'),
('LC01', 'NV0004', '2024-11-11', '08:03', '17:05'),
('LC01', 'NV0004', '2024-11-12', '08:00', '17:00'),
('LC02', 'NV0004', '2024-11-13', '08:25', '16:40'),
('LC01', 'NV0004', '2024-11-14', '08:07', '17:08'),
('LC01', 'NV0004', '2024-11-15', '08:00', '17:00'),
('LC01', 'NV0004', '2024-11-16', '08:02', '17:10'),
('LC01', 'NV0004', '2024-11-18', '08:00', '17:00'),
('LC02', 'NV0004', '2024-11-19', '08:30', '16:30'),
('LC01', 'NV0004', '2024-11-20', '08:01', '17:04'),
('LC01', 'NV0004', '2024-11-21', '08:00', '17:03'),
('LC01', 'NV0004', '2024-11-22', '08:03', '17:00'),
('LC02', 'NV0004', '2024-11-23', '08:20', '16:40'),
('LC01', 'NV0004', '2024-11-25', '08:00', '17:05'),
('LC01', 'NV0004', '2024-11-26', '08:04', '17:00'),
('LC02', 'NV0004', '2024-11-27', '08:25', '16:50'),
('LC01', 'NV0004', '2024-11-28', '08:00', '17:00'),
('LC01', 'NV0004', '2024-11-29', '08:06', '17:10'),
('LC01', 'NV0004', '2024-11-30', '08:00', '17:02');
go
INSERT INTO LoaiCong_NhanVien (MaLoaiCong, MaNV, NgayLam, GioVao, GioRa)
VALUES
('LC01', 'NV0005', '2024-12-01', '08:00', '17:00'),
('LC01', 'NV0005', '2024-12-02', '08:02', '17:05'),
('LC02', 'NV0005', '2024-12-03', '08:25', '16:50'),
('LC01', 'NV0005', '2024-12-04', '08:01', '17:04'),
('LC01', 'NV0005', '2024-12-05', '08:00', '17:00'),
('LC01', 'NV0005', '2024-12-06', '08:03', '17:06'),
('LC01', 'NV0005', '2024-12-07', '08:00', '17:08'),
('LC02', 'NV0005', '2024-12-08', '08:20', '16:40'),
('LC01', 'NV0005', '2024-12-09', '08:02', '17:04'),
('LC01', 'NV0005', '2024-12-10', '08:00', '17:05'),
('LC02', 'NV0005', '2024-12-11', '08:30', '16:35'),
('LC01', 'NV0005', '2024-12-12', '08:01', '17:03'),
('LC01', 'NV0005', '2024-12-13', '08:00', '17:00'),
('LC02', 'NV0005', '2024-12-14', '08:22', '16:45'),
('LC01', 'NV0005', '2024-12-15', '08:03', '17:05'),
('LC01', 'NV0005', '2024-12-16', '08:00', '17:00'),
('LC02', 'NV0005', '2024-12-17', '08:28', '16:55'),
('LC01', 'NV0005', '2024-12-18', '08:00', '17:02'),
('LC01', 'NV0005', '2024-12-19', '08:01', '17:05'),
('LC01', 'NV0005', '2024-12-20', '08:00', '17:00'),
('LC01', 'NV0005', '2024-12-21', '08:03', '17:03'),
('LC02', 'NV0005', '2024-12-22', '08:20', '16:40'),
('LC01', 'NV0005', '2024-12-23', '08:00', '17:05'),
('LC01', 'NV0005', '2024-12-24', '08:04', '17:00'),
('LC02', 'NV0005', '2024-12-25', '08:25', '16:50'),
('LC01', 'NV0005', '2024-12-26', '08:00', '17:00'),
('LC01', 'NV0005', '2024-12-27', '08:06', '17:10'),
('LC01', 'NV0005', '2024-12-28', '08:00', '17:02'),
('LC01', 'NV0005', '2024-12-29', '08:03', '17:05'),
('LC01', 'NV0005', '2024-12-30', '08:00', '17:00'),
('LC01', 'NV0005', '2024-12-31', '08:02', '17:10');
go

-- TĂNG CA - NHÂN VIÊN
CREATE TABLE TangCa_NhanVien (
    MaNV VARCHAR(10),
    NgayTangCa DATE NOT NULL,
    SoGioTangCa INT CHECK (SoGioTangCa >= 0),
    PRIMARY KEY (MaNV, NgayTangCa),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO
INSERT INTO TangCa_NhanVien (MaNV, NgayTangCa, SoGioTangCa)
VALUES
('NV0002', '2024-11-05', 2),
('NV0002', '2024-11-10', 3);

INSERT INTO TangCa_NhanVien (MaNV, NgayTangCa, SoGioTangCa)
VALUES
('NV0003', '2024-11-05', 2),
('NV0003', '2024-11-14', 1),
('NV0003', '2024-12-03', 3),
('NV0003', '2024-12-21', 2);


-- PHỤ CẤP - NHÂN VIÊN
CREATE TABLE PhuCap_NhanVien (
    MaPhuCap VARCHAR(10),
    MaNV VARCHAR(10),
    PRIMARY KEY (MaPhuCap, MaNV),
    FOREIGN KEY (MaPhuCap) REFERENCES PhuCap(MaPhuCap),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO
INSERT INTO PhuCap_NhanVien (MaPhuCap, MaNV)
VALUES
('PC01', 'NV0002'),
('PC03', 'NV0002');
INSERT INTO PhuCap_NhanVien (MaPhuCap, MaNV)
VALUES
('PC01', 'NV0003'),
('PC03', 'NV0003');
INSERT INTO PhuCap_NhanVien (MaPhuCap, MaNV)
VALUES
('PC01', 'NV0004');
INSERT INTO PhuCap_NhanVien (MaPhuCap, MaNV)
VALUES
('PC01', 'NV0005');


-- KHEN THƯỞNG - NHÂN VIÊN
CREATE TABLE Khen_NhanVien (
    MaKhenThuong VARCHAR(10),
    MaNV VARCHAR(10),
    NgayKhenThuong DATE,
    PRIMARY KEY (MaKhenThuong, MaNV),
    FOREIGN KEY (MaKhenThuong) REFERENCES KhenThuong(MaKhenThuong),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO
INSERT INTO KhenThuong VALUES
('KT01', N'Thưởng đạt KPI tháng', 500000);
INSERT INTO KhenThuong VALUES
('KT02', N'Nhân viên xuất sắc tháng', 700000),
('KT03', N'Thưởng vượt KPI tháng', 800000),
('KT04', N'Thưởng chuyên cần', 300000),
('KT05', N'Teamwork xuất sắc', 400000),
('KT06', N'Sáng kiến cải tiến quy trình', 1000000),
('KT07', N'Đề xuất tiết kiệm chi phí', 1200000),
('KT08', N'Thưởng đột xuất', 500000);


INSERT INTO Khen_NhanVien (MaKhenThuong, MaNV, NgayKhenThuong)
VALUES
('KT01', 'NV0002', '2024-11-15');


-- KỶ LUẬT - NHÂN VIÊN
CREATE TABLE KiLuat_NhanVien (
    MaKiLuat VARCHAR(10),
    MaNV VARCHAR(10),
    NgayKiLuat DATE,
    PRIMARY KEY (MaKiLuat, MaNV),
    FOREIGN KEY (MaKiLuat) REFERENCES KiLuat(MaKiLuat),
    FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV)
);
GO
INSERT INTO KiLuat_NhanVien (MaKiLuat, MaNV, NgayKiLuat)
VALUES
('KL01', 'NV0003', '2024-12-10');



INSERT INTO HopDong (
    MaHopDong, ThoiHan, NgayBatDau, NgayKetThuc, NoiDung, LanKi, HeSoLuong, MaNV, LuongCoBan
)
VALUES 
('HD0001', 12, '2024-01-01', '2024-12-31', N'Hợp đồng lao động 1 năm', 1, 1.5, 'NV0001', 15000000);
INSERT INTO TangCa_NhanVien (MaNV, NgayTangCa, SoGioTangCa)
VALUES
('NV0001', '2024-11-03', 2),
('NV0001', '2024-11-04', 3);

INSERT INTO PhuCap_NhanVien (MaPhuCap, MaNV)
VALUES
('PC01', 'NV0001'), 
('PC02', 'NV0001');

INSERT INTO Khen_NhanVien (MaKhenThuong, MaNV, NgayKhenThuong)
VALUES
('KT01', 'NV0001', '2024-06-15'),
('KT02', 'NV0001', '2024-09-20'); 

INSERT INTO LoaiCong_NhanVien (MaLoaiCong, MaNV, NgayLam, GioVao, GioRa)
VALUES
('LC01', 'NV0001', '2024-11-01', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-04', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-05', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-06', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-07', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-08', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-11', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-12', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-13', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-14', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-15', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-18', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-19', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-20', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-21', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-22', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-25', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-26', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-27', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-28', '08:00', '17:00'),
('LC01', 'NV0001', '2024-11-29', '08:00', '17:00');

INSERT INTO LoaiCong_NhanVien (MaLoaiCong, MaNV, NgayLam, GioVao, GioRa)
VALUES
('LC01', 'NV0001', '2024-12-02', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-03', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-04', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-05', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-06', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-09', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-10', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-11', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-12', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-13', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-16', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-17', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-18', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-19', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-20', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-23', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-24', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-25', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-26', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-27', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-30', '08:00', '17:00'),
('LC01', 'NV0001', '2024-12-31', '08:00', '17:00');
