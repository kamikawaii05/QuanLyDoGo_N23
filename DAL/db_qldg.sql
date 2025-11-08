USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = N'QLDG')
BEGIN
    ALTER DATABASE QLDG SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QLDG;
END
GO

CREATE DATABASE QLDG;
GO

USE QLDG;
GO

--======== Quản lý tài khoản ========--
-- Bảng Vai Trò
CREATE TABLE VaiTro (
    MaVaiTro INT PRIMARY KEY,
    TenVaiTro NVARCHAR(20) NOT NULL UNIQUE
);
GO

-- Thêm dữ liệu vai trò mặc định
INSERT INTO VaiTro (MaVaiTro, TenVaiTro)
VALUES
    (1, N'Quản trị viên'),
    (2, N'Nhân viên bán hàng');
GO

-- Bảng Người Dùng
CREATE TABLE NguoiDung (
    ID_An INT IDENTITY(1,1) NOT NULL, -- Cột ẩn tự tăng
    MaND AS ('ND' + RIGHT('000000' + CAST(ID_An AS VARCHAR(6)), 6)) PERSISTED PRIMARY KEY,
    HoTen NVARCHAR(50) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    MatKhau VARBINARY(64) NOT NULL,   -- Lưu mật khẩu đã được băm (hashed)
    Sdt VARCHAR(15) NULL UNIQUE,
    AnhDaiDien NVARCHAR(255) NULL,    -- Lưu đường dẫn tới file ảnh
    MaVaiTro INT NOT NULL FOREIGN KEY (MaVaiTro) REFERENCES VaiTro(MaVaiTro),
    TrangThaiKhoa BIT NOT NULL DEFAULT 0, -- 0: Không khóa, 1: Bị khóa
    TrangThaiHoatDong BIT NOT NULL DEFAULT 0   -- 0: Online, 1: Offline
);
GO

-- Thêm tài khoản Admin mặc định (admin@gmail.com / admin)
INSERT INTO NguoiDung (HoTen, Email, MatKhau, MaVaiTro, TrangThaiKhoa, TrangThaiHoatDong)
VALUES
    (N'Quản trị viên hệ thống', 
     N'admin@gmail.com', 
     HASHBYTES('SHA2_256', N'admin'), 
     1,  -- (Admin)
     0,  -- Không khóa
     0   -- Đang làm việc
    );
GO

--======== Quản lý khách hàng ========--
-- Bảng Khách Hàng
CREATE TABLE KhachHang (
    ID_An INT IDENTITY(1,1) NOT NULL,
    MaKH AS ('KH' + RIGHT('000000' + CAST(ID_An AS VARCHAR(6)), 6)) PERSISTED PRIMARY KEY,
    HoTen NVARCHAR(50) NOT NULL,
    Sdt VARCHAR(15) NOT NULL UNIQUE, 
    DiaChi NVARCHAR(255) NOT NULL,
    NgayTao DATE NOT NULL DEFAULT GETDATE()
);
GO

--======== Quản lý Sản Phẩm ========--
-- Bảng Sản Phẩm
CREATE TABLE SanPham (
    ID_An INT IDENTITY(1,1) NOT NULL,
    MaSP AS ('SP' + RIGHT('000000' + CAST(ID_An AS VARCHAR(6)), 6)) PERSISTED PRIMARY KEY,
    TenSP NVARCHAR(255) NOT NULL,
    MoTa NVARCHAR(500) NULL,
    HinhAnh NVARCHAR(255) NULL, -- Đường dẫn ảnh
    GiaGoc BIGINT NOT NULL CHECK (GiaGoc >= 0),
    GiaBan BIGINT NOT NULL,
    SoLuongTon INT NOT NULL DEFAULT 0 CHECK (SoLuongTon >= 0),
    SoLuongToiThieu INT NOT NULL DEFAULT 5 CHECK (SoLuongToiThieu >= 0), 
    NgayTao DATE NOT NULL DEFAULT GETDATE(),
    CONSTRAINT CK_SanPham_GiaBan CHECK (GiaBan >= GiaGoc)
);
GO

--======== Xử lý giao dịch ========--
-- Bảng Hóa Đơn
CREATE TABLE HoaDon (
    ID_An INT IDENTITY(1,1) NOT NULL,
    MaHD AS ('HD' + RIGHT('000000' + CAST(ID_An AS VARCHAR(6)), 6)) PERSISTED PRIMARY KEY,
    MaKH VARCHAR(8) NOT NULL FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    MaNV VARCHAR(8) NOT NULL FOREIGN KEY (MaNV) REFERENCES NguoiDung(MaND),
    NgayTao DATE NOT NULL DEFAULT GETDATE(),
    TongTien BIGINT NOT NULL DEFAULT 0 CHECK (TongTien >= 0),
    TienKhachDua BIGINT NOT NULL,
    TienThua BIGINT NOT NULL,
    GhiChu NVARCHAR(500) NULL,
    CONSTRAINT CK_DonHang_TienKhachDua CHECK (TienKhachDua >= TienThua)
);
GO

-- Bảng Chi Tiết Hóa Đơn
CREATE TABLE CTHD (
    MaHD VARCHAR(8) NOT NULL,
    MaSP VARCHAR(8) NOT NULL,    
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia BIGINT NOT NULL CHECK (DonGia >= 0), -- Chính là GiaBan của SanPham tại lúc bán
    ThanhTien AS (CONVERT(BIGINT, SoLuong) * DonGia) PERSISTED,
    CONSTRAINT PK_ChiTietDonHang PRIMARY KEY (MaHD, MaSP),
    -- ON DELETE CASCADE: Nếu xóa Đơn Hàng, chi tiết đơn hàng cũng bị xóa
    CONSTRAINT FK_ChiTietDonHang_DonHang FOREIGN KEY (MaHD) REFERENCES HoaDon(MaHD) ON DELETE CASCADE,
    -- ON DELETE NO ACTION: Không cho phép xóa Sản Phẩm nếu nó đã có trong 1 chi tiết đơn hàng
    CONSTRAINT FK_ChiTietDonHang_SanPham FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP) ON DELETE NO ACTION
);
GO

--======== Các ràng buộc ========--
-- Trigger 1: Tự động giảm số lượng tồn kho khi thêm/cập nhật CTHD
CREATE TRIGGER TG_GiamSoLuongTonKho
ON CTHD
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- 1. Tính toán tổng chênh lệch số lượng cho MỖI MaSP
    SELECT 
        i.MaSP,
        SUM(i.SoLuong - ISNULL(d.SoLuong, 0)) AS TongSoLuongChenhLech
    INTO #TempChanges
    FROM inserted i
    LEFT JOIN deleted d ON i.MaHD = d.MaHD AND i.MaSP = d.MaSP
    GROUP BY i.MaSP;

    -- 2. Kiểm tra xem có sản phẩm nào không đủ hàng không
    IF EXISTS (
        SELECT 1
        FROM SanPham sp
        JOIN #TempChanges tc ON sp.MaSP = tc.MaSP
        WHERE sp.SoLuongTon < tc.TongSoLuongChenhLech AND tc.TongSoLuongChenhLech > 0
    )
    BEGIN
        -- Hủy giao dịch và báo lỗi
        RAISERROR (N'Không đủ số lượng tồn kho cho một hoặc nhiều sản phẩm.', 16, 1);
        ROLLBACK TRANSACTION;
        DROP TABLE #TempChanges; -- Đảm bảo drop table ngay cả khi lỗi
        RETURN;
    END

    -- 3. Cập nhật lại số lượng tồn kho
    UPDATE SanPham
    SET SoLuongTon = SanPham.SoLuongTon - tc.TongSoLuongChenhLech
    FROM SanPham
    JOIN #TempChanges tc ON SanPham.MaSP = tc.MaSP;

    -- 4. Dọn dẹp
    DROP TABLE #TempChanges;
END;
GO

-- Trigger 2: Tự động tăng (trả) lại số lượng tồn kho khi xóa CTHD
CREATE TRIGGER TG_TraSoLuongKhiHuy
ON CTHD
FOR DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Cập nhật trả lại số lượng
    UPDATE SanPham
    SET SoLuongTon = SoLuongTon + d.SoLuong
    FROM SanPham sp
    JOIN deleted d ON sp.MaSP = d.MaSP;
END;
GO

-- Trigger 3: Tự động cập nhật TongTien trong HoaDon khi CTHD thay đổi
CREATE TRIGGER TG_CapNhatTongTienDonHang
ON CTHD
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Cập nhật TongTien cho các đơn hàng bị ảnh hưởng (từ cả inserted và deleted)
    UPDATE HoaDon
    SET TongTien = ISNULL((SELECT SUM(ThanhTien) 
                           FROM CTHD 
                           WHERE CTHD.MaHD = HoaDon.MaHD), 0)
    WHERE MaHD IN (SELECT MaHD FROM inserted UNION SELECT MaHD FROM deleted);
    
    -- Cập nhật lại Tiền thừa sau khi TongTien thay đổi
    -- Giả định TienKhachDua không đổi khi cập nhật chi tiết
    UPDATE HoaDon
    SET TienThua = TienKhachDua - TongTien
    WHERE MaHD IN (SELECT MaHD FROM inserted UNION SELECT MaHD FROM deleted);
    
    -- Kiểm tra nếu Tiền thừa bị âm (do sửa đơn hàng) -> Hủy bỏ
    IF EXISTS (SELECT 1 FROM HoaDon WHERE TienThua < 0 AND MaHD IN (SELECT MaHD FROM inserted UNION SELECT MaHD FROM deleted))
    BEGIN
        RAISERROR (N'Cập nhật chi tiết thất bại. Tổng tiền mới vượt quá số tiền khách đã đưa.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END

END;
GO

--======== Thêm dữ liệu kiểm thử ========--
INSERT INTO NguoiDung (HoTen, Email, MatKhau, Sdt, MaVaiTro, TrangThaiKhoa, TrangThaiHoatDong)
VALUES
(N'Nguyễn Văn An', N'nvan@gmail.com', HASHBYTES('SHA2_256', N'123Abc'), '0912345678', 2, 0, 0),
(N'Trần Thị Bích', N'ttbich@gmail.com', HASHBYTES('SHA2_256', N'123Abc'), '0987654321', 2, 0, 0),
(N'Lê Minh Công', N'lmcong@gmail.com', HASHBYTES('SHA2_256', N'123Abc'), '0905123123', 2, 0, 0);
GO

INSERT INTO KhachHang (HoTen, Sdt, DiaChi)
VALUES
(N'Trần Văn Anh', '0303123456', N'123 Nguyễn Huệ, P. Bến Nghé, Quận 1, TP. HCM'),
(N'Lê Thị Bình', '0404789123', N'456 Lê Lợi, P. 10, Quận Gò Vấp, TP. HCM'),
(N'Nguyễn Hữu Cảnh', '0505555888', N'789 CMT8, P. 15, Quận 10, TP. HCM');
GO

INSERT INTO SanPham (TenSP, MoTa, GiaGoc, GiaBan, SoLuongTon, SoLuongToiThieu)
VALUES
(N'Bàn Ăn Gỗ Sồi', N'Bộ bàn ăn gia đình làm từ gỗ sồi tự nhiên, kiểu dáng hiện đại.', 6000000, 8500000, 20, 5),
(N'Ghế Sofa Băng Vải Nỉ', N'Sofa băng 3 chỗ ngồi, bọc vải nỉ cao cấp, chân gỗ.', 4500000, 5800000, 15, 3),
(N'Tủ Quần Áo 3 Cánh Gỗ MDF', N'Tủ quần áo 3 cánh, chất liệu gỗ MDF lõi xanh chống ẩm.', 3200000, 4500000, 30, 10);
GO

INSERT INTO HoaDon (MaKH, MaNV, TienKhachDua, TienThua, GhiChu)
VALUES
('KH000001', 'ND000002', 15000000, 15000000, N'Giao hàng vào cuối tuần'), 
('KH000002', 'ND000002', 6000000, 6000000, N'Khách hàng tự vận chuyển'),  
('KH000003', 'ND000001', 10000000, 10000000, NULL);                     
GO

--======== Thêm dữ liệu CTHD để kiểm tra ràng buộc ========--

BEGIN TRANSACTION;
-- Hóa đơn 1 (HD000001): Mua 1 Bàn ăn (8.5tr) và 1 Ghế Sofa (5.8tr)
-- Tổng: 14.300.000. Khách đưa 15.000.000.
INSERT INTO CTHD (MaHD, MaSP, SoLuong, DonGia)
VALUES
    ('HD000001', 'SP000001', 1, 8500000),
    ('HD000001', 'SP000002', 1, 5800000);
GO

SELECT * FROM HoaDon WHERE MaHD = 'HD000001'; --Cập nhật tổng tiền hóa đơn 1 chưa được

-- Hóa đơn 2 (HD000002): Mua 1 Ghế Sofa (5.8tr)
-- Tổng: 5.800.000. Khách đưa 6.000.000.
INSERT INTO CTHD (MaHD, MaSP, SoLuong, DonGia)
VALUES
    ('HD000002', 'SP000002', 1, 5800000);
GO

-- Test UPDATE (Giảm số lượng): Kiểm tra TG_GiamSoLuongTonKho (phải trả lại hàng) và TG_CapNhatTongTienDonHang
UPDATE CTHD SET SoLuong = 1 WHERE MaHD = 'HD000003' AND MaSP = 'SP000003';

SELECT * FROM SanPham WHERE MaSP = 'SP000003';
SELECT * FROM HoaDon WHERE MaHD = 'HD000003'; 

-- Hóa đơn 3 (HD000003): Mua 2 Tủ quần áo (2 * 4.5tr = 9tr)
-- Tổng: 9.000.000. Khách đưa 10.000.000.
INSERT INTO CTHD (MaHD, MaSP, SoLuong, DonGia)
VALUES
    ('HD000003', 'SP000003', 2, 4500000);
GO

-- Test DELETE (Xóa chi tiết): Kiểm tra TG_TraSoLuongKhiHuy và TG_CapNhatTongTienDonHang
DELETE FROM CTHD WHERE MaHD = 'HD000002' AND MaSP = 'SP000002';

SELECT * FROM SanPham WHERE MaSP = 'SP000002'; 
SELECT * FROM HoaDon WHERE MaHD = 'HD000002'; 

-- Hủy bỏ mọi thay đổi đã thực hiện trong kịch bản test
ROLLBACK TRANSACTION;
GO