

IF DB_ID(N'2400004519') IS NULL
BEGIN
    CREATE DATABASE [2400004519];
END
GO

USE [2400004519];
GO

IF OBJECT_ID(N'dbo.ChiTietHoaDon', N'U') IS NOT NULL DROP TABLE [dbo].[ChiTietHoaDon];
IF OBJECT_ID(N'dbo.HoaDon', N'U')        IS NOT NULL DROP TABLE [dbo].[HoaDon];
IF OBJECT_ID(N'dbo.SanPham', N'U')       IS NOT NULL DROP TABLE [dbo].[SanPham];
IF OBJECT_ID(N'dbo.UserDB', N'U')        IS NOT NULL DROP TABLE [dbo].[UserDB];
GO

-- =========================================================================
-- 1. BANG TAI KHOAN NGUOI DUNG (UserDB)
-- =========================================================================
CREATE TABLE [dbo].[UserDB] (
    [Account]        NVARCHAR(50)  NOT NULL PRIMARY KEY,
    [Password]       NVARCHAR(50)  NOT NULL,
    [UserName]       NVARCHAR(100) NOT NULL,
    [Age]            INT           NOT NULL DEFAULT 20,
    [IsNewlyAccount] CHAR(1)       NOT NULL DEFAULT 'F',
    [IsActivated]    CHAR(1)       NOT NULL DEFAULT 'T',
    [IsDeleted]      CHAR(1)       NOT NULL DEFAULT 'F'
);
GO

INSERT INTO [dbo].[UserDB] ([Account], [Password], [UserName], [Age], [IsNewlyAccount], [IsActivated], [IsDeleted])
VALUES
(N'admin',               N'123456', N'Quản Trị Viên (Admin)', 25, 'F', 'T', 'F'),
(N'2400004519',          N'123456', N'Sinh Viên 2400004519',   20, 'F', 'T', 'F'),
(N'sinhvien@ntt.edu.vn', N'123456', N'Sinh Viên NTTU',         20, 'F', 'T', 'F');
GO

-- =========================================================================
-- 2. BANG SAN PHAM TRA SUA (SanPham)
-- =========================================================================
CREATE TABLE [dbo].[SanPham] (
    [MaSP]        INT            IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [LoaiSanPham] NVARCHAR(100)  NOT NULL,
    [TenSanPham]  NVARCHAR(200)  NOT NULL,
    [DonGia]      INT            NOT NULL,
    [MoTa]        NVARCHAR(MAX)  NULL,
    [HinhAnh]     NVARCHAR(255)  NULL,
    [DoDamTra]    INT            NOT NULL DEFAULT 5,
    [VungTra]     NVARCHAR(150)  NULL,
    [PhuongPhapU] NVARCHAR(150)  NULL,
    [NhanNoiBat]  NVARCHAR(50)   NULL
);
GO

INSERT INTO [dbo].[SanPham] ([LoaiSanPham], [TenSanPham], [DonGia], [MoTa], [HinhAnh], [DoDamTra], [VungTra], [PhuongPhapU], [NhanNoiBat])
VALUES
(N'Ô Long Nướng',
 N'Trà sữa ô long nướng đậm vị',
 32000,
 N'Vị trà ô long nướng đặc trưng thơm lừng, rang than thủ công tạo hương khói nhẹ quyện caramel, hòa cùng sữa tươi thanh béo giữ trọn hậu vị trà đậm đà.',
 N'/Content/images/opt_olong.jpg',
 5, N'Bảo Lộc, Lâm Đồng', N'Ủ nóng 92°C • 12 phút', N'Bán chạy #1'),

(N'Matcha Nhật Bản',
 N'Trà sữa matcha trân châu Uji',
 35000,
 N'Hương vị matcha Nhật Bản đậm đà, thanh mát. Bột trà xanh Uji hạng nhất đánh tay cùng lớp sữa mịn và trân châu đường đen dai giòn.',
 N'/Content/images/opt_matcha.jpg',
 5, N'Uji, Kyoto, Nhật Bản', N'Đánh chổi Chasen thủ công', N'Đậm trà 5/5'),

(N'Hồng Trà Đậm',
 N'Trà sữa truyền thống đậm trà',
 25000,
 N'Trà sữa thơm béo kết hợp trân châu đen dai giòn, sử dụng cốt hồng trà ủ đậm gấp 1.5 lần cho hương vị cân bằng, không bị ngọt gắt.',
 N'/Content/images/opt_hongtra.jpg',
 4, N'Hồng trà Shan Tuyết', N'Ủ 2 lần • Lá nguyên', N'Kinh điển'),

(N'Hồng Trà Đậm',
 N'Hồng trà sữa trân châu trắng',
 29000,
 N'Hồng trà cổ thụ lên men toàn phần mang sắc nước hổ phách sẫm và hương mật ong rừng, kết hợp trân châu trắng 3Q giòn sần sật cực bắt vị.',
 N'/Content/images/opt_hongtra_trang.jpg',
 5, N'Tà Xùa, Sơn La', N'Ủ chậm 95°C • 10 phút', N'Thanh mát'),

(N'Ô Long Nướng',
 N'Trà sữa Thiết Quan Âm kem sữa',
 38000,
 N'Thiết Quan Âm nổi tiếng với hương hoa lan thoang thoảng và độ đậm dày đặc trưng, phủ lớp kem sữa mịn làm dịu vị chát đầu lưỡi.',
 N'/Content/images/opt_thietquanam.jpg',
 4, N'An Khê • Ô Long bán lên men', N'Ủ chậm 90°C • 10 phút', N'Đặc trưng'),

(N'Lục Trà & Lài',
 N'Trà sữa lài nguyên lá đậm hương',
 28000,
 N'Lục trà xanh ướp 5 lần hoa lài tươi tự nhiên, ủ ở nhiệt độ chuẩn 80°C giữ hương thơm thanh khiết mà vẫn đậm vị trà xanh.',
 N'/Content/images/opt_lai.jpg',
 4, N'Thái Nguyên • Ướp hoa tươi', N'Ủ 80°C • Tránh đắng gắt', N'Thơm hoa lài'),

(N'Lục Trà & Lài',
 N'Trà sữa gạo rang Genmaicha',
 31000,
 N'Sự hòa quyện thú vị giữa lục trà thanh chát và gạo lứt rang vàng thơm bùi, nhẹ nhàng nhưng vẫn giữ được chiều sâu vị trà rang.',
 N'/Content/images/opt_genmaicha.jpg',
 3, N'Lục trà • Gạo lứt rang', N'Ủ 85°C • 6 phút', N'Thơm bùi'),

(N'Hồng Trà Đậm',
 N'Hồng trà Assam kem cheese mặn',
 39000,
 N'Nền hồng trà Assam chát mạnh, hương mạch nha nồng ấm, phủ lớp kem cheese muối biển đánh bông sánh mịn.',
 N'/Content/images/opt_assam_cheese.jpg',
 5, N'Assam, Ấn Độ', N'Ủ áp suất đậm đặc', N'Mới ra mắt');
GO

-- =========================================================================
-- 3. BANG HOA DON THANH TOAN (HoaDon)
-- =========================================================================
CREATE TABLE [dbo].[HoaDon] (
    [MaHD]         NVARCHAR(30)  NOT NULL PRIMARY KEY,
    [Account]      NVARCHAR(50)  NOT NULL,
    [NguoiNhan]    NVARCHAR(100) NOT NULL,
    [SoDienThoai]  NVARCHAR(20)  NULL,
    [HinhThucNhan] NVARCHAR(150) NOT NULL,
    [PhuongThucTT] NVARCHAR(100) NOT NULL,
    [NgayLap]      DATETIME      NOT NULL DEFAULT GETDATE(),
    [TamTinh]      INT           NOT NULL,
    [GiamGia]      INT           NOT NULL DEFAULT 0,
    [PhiGiaoHang]  INT           NOT NULL DEFAULT 0,
    [TongTien]     INT           NOT NULL,
    CONSTRAINT [FK_HoaDon_UserDB] FOREIGN KEY ([Account]) REFERENCES [dbo].[UserDB]([Account])
);
GO

-- =========================================================================
-- 4. BANG CHI TIET HOA DON (ChiTietHoaDon)
-- =========================================================================
CREATE TABLE [dbo].[ChiTietHoaDon] (
    [Id]         INT           IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [MaHD]       NVARCHAR(30)  NOT NULL,
    [MaSP]       INT           NOT NULL,
    [TenSanPham] NVARCHAR(200) NOT NULL,
    [TuyChon]    NVARCHAR(300) NULL,
    [SoLuong]    INT           NOT NULL,
    [DonGia]     INT           NOT NULL,
    [ThanhTien]  INT           NOT NULL,
    CONSTRAINT [FK_ChiTietHoaDon_HoaDon]  FOREIGN KEY ([MaHD]) REFERENCES [dbo].[HoaDon]([MaHD]) ON DELETE CASCADE,
    CONSTRAINT [FK_ChiTietHoaDon_SanPham] FOREIGN KEY ([MaSP]) REFERENCES [dbo].[SanPham]([MaSP])
);
GO

-- =========================================================================
-- 5. DU LIEU MAU HOA DON DE KIEM TRA NHANH
-- =========================================================================
INSERT INTO [dbo].[HoaDon] ([MaHD], [Account], [NguoiNhan], [SoDienThoai], [HinhThucNhan], [PhuongThucTT], [NgayLap], [TamTinh], [GiamGia], [PhiGiaoHang], [TongTien])
VALUES
(N'HD-20261210-1001', N'admin', N'Quản Trị Viên (Admin)', N'0901234567', N'Nhận tại quầy', N'Tiền mặt khi nhận', '2026-12-10 19:30:00', 73000, 0, 0, 73000),
(N'HD-20261210-1002', N'2400004519', N'Sinh Viên 2400004519', N'0912345678', N'Giao tận nơi (300A Nguyễn Tất Thành, Q.4)', N'Chuyển khoản QR / Ngân hàng', '2026-12-10 20:15:00', 55000, 5500, 15000, 64500);
GO

INSERT INTO [dbo].[ChiTietHoaDon] ([MaHD], [MaSP], [TenSanPham], [TuyChon], [SoLuong], [DonGia], [ThanhTien])
VALUES
(N'HD-20261210-1001', 1, N'Trà sữa ô long nướng đậm vị',  N'Size M • 50% đường • 100% đá • Trân châu đường đen', 1, 38000, 38000),
(N'HD-20261210-1001', 2, N'Trà sữa matcha trân châu Uji',  N'Size M • 50% đường • 100% đá', 1, 35000, 35000),
(N'HD-20261210-1002', 8, N'Hồng trà Assam kem cheese mặn', N'Size L • 30% đường • 50% đá • Thạch Ô Long giòn', 1, 55000, 55000);
GO

-- Kiem tra nhanh ket qua sau khi chay
SELECT * FROM [dbo].[UserDB];
SELECT * FROM [dbo].[SanPham];
SELECT * FROM [dbo].[HoaDon];
SELECT * FROM [dbo].[ChiTietHoaDon];
GO