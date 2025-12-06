--========================================================
-- Drop existing database (if any)
--========================================================
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'FurnitureDB')
BEGIN
    ALTER DATABASE FurnitureDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE FurnitureDB;
END
GO

    DROP DATABASE FurnitureDB;


CREATE DATABASE FurnitureDB;
GO


USE master;
GO

SELECT name FROM sys.databases WHERE name = 'FurnitureDB';

USE FurnitureDB;
GO



--========================================================
-- 1. Role Management
--========================================================
CREATE TABLE Roles (
    RoleID INT PRIMARY KEY,
    RoleName NVARCHAR(50) NOT NULL UNIQUE
);
GO

INSERT INTO Roles (RoleID, RoleName)
VALUES
(1, N'Admin'),
(2, N'Staff');
GO

--========================================================
-- 2. User Management
--========================================================
CREATE TABLE Users (
    ID_An INT IDENTITY(1,1) NOT NULL,
    UserID AS ('US' + RIGHT('000000' + CAST(ID_An AS VARCHAR(6)), 6)) PERSISTED PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    PasswordHash VARBINARY(32) NOT NULL,
    Phone VARCHAR(15),
    Email NVARCHAR(100) NOT NULL UNIQUE,
    Avatar NVARCHAR(255) NULL,
    RoleID INT NOT NULL FOREIGN KEY REFERENCES Roles(RoleID),
    IsLocked BIT NOT NULL DEFAULT 0,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE(),
    LastLogin DATETIME NULL,
	IsFirstLogin BIT NOT NULL DEFAULT 1
);
GO

ALTER TABLE Users DROP CONSTRAINT [Tên_Constraint_Unique_Của_Phone];




-- Default admin account
INSERT INTO Users (FullName, Email, PasswordHash, RoleID)
VALUES
(N'Staff', N'staff@gmail.com', HASHBYTES('SHA2_256', N'staff'), 1);
GO
select * from Users;
--========================================================
-- 3. Customer Management
--========================================================
CREATE TABLE Customers (
    ID_An INT IDENTITY(1,1) NOT NULL,
    CustomerID AS ('CU' + RIGHT('000000' + CAST(ID_An AS VARCHAR(6)), 6)) PERSISTED PRIMARY KEY,
    FullName NVARCHAR(100) NOT NULL,
    Phone VARCHAR(15) NOT NULL UNIQUE,
    Email NVARCHAR(100) NULL UNIQUE,
    Address NVARCHAR(255) NOT NULL,
    Note NVARCHAR(255) NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

INSERT INTO Customers (FullName, Phone, Email, Address, Note)
VALUES
(N'hihi', N'hihi@gmail.com', '012345678', N'Ha noi', '');
GO

--========================================================
-- 4. Product Catalog
--========================================================
CREATE TABLE Categories (
    CategoryID INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL UNIQUE
);
GO

INSERT INTO Categories (CategoryName)
VALUES (N'Dining Furniture'), (N'Sofa'), (N'Wardrobe'), (N'Shelves'), (N'Bed');
GO

CREATE TABLE Products (
    ID_An INT IDENTITY(1,1) NOT NULL,
    ProductID AS ('PR' + RIGHT('000000' + CAST(ID_An AS VARCHAR(6)), 6)) PERSISTED PRIMARY KEY,
    CategoryID INT FOREIGN KEY REFERENCES Categories(CategoryID),
    ProductName NVARCHAR(255) NOT NULL,
    Description NVARCHAR(500) NULL,
    ImagePath NVARCHAR(255) NULL,
    CostPrice BIGINT NOT NULL CHECK (CostPrice >= 0),
    SalePrice BIGINT NOT NULL CHECK (SalePrice >= CostPrice),
    StockQty INT NOT NULL DEFAULT 0 CHECK (StockQty >= 0),
    MinStockQty INT NOT NULL DEFAULT 5 CHECK (MinStockQty >= 0),
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

--========================================================
-- 5. Purchase (Inventory Inflow)
--========================================================
CREATE TABLE Suppliers (
    SupplierID INT IDENTITY(1,1) PRIMARY KEY,
    SupplierName NVARCHAR(100) NOT NULL,
    Phone VARCHAR(20) NULL,
    Address NVARCHAR(255) NULL,
    Email NVARCHAR(100) NULL
);
GO

CREATE TABLE PurchaseOrders (
    ID_An INT IDENTITY(1,1) NOT NULL,
    PurchaseID AS ('PO' + RIGHT('000000' + CAST(ID_An AS VARCHAR(6)), 6)) PERSISTED PRIMARY KEY,
    SupplierID INT FOREIGN KEY REFERENCES Suppliers(SupplierID),
    EmployeeID VARCHAR(8) NOT NULL FOREIGN KEY REFERENCES Users(UserID),
    OrderDate DATETIME DEFAULT GETDATE(),
    TotalAmount BIGINT DEFAULT 0
);
GO

CREATE TABLE PurchaseDetails (
    PurchaseID VARCHAR(8) NOT NULL,
    ProductID VARCHAR(8) NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitCost BIGINT NOT NULL CHECK (UnitCost >= 0),
    LineTotal AS (Quantity * UnitCost) PERSISTED,
    CONSTRAINT PK_PurchaseDetails PRIMARY KEY (PurchaseID, ProductID),
    CONSTRAINT FK_PurchaseDetails_Order FOREIGN KEY (PurchaseID) REFERENCES PurchaseOrders(PurchaseID) ON DELETE CASCADE,
    CONSTRAINT FK_PurchaseDetails_Product FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);
GO

-- Trigger: Increase stock when receiving goods
CREATE TRIGGER TR_IncreaseStock_OnPurchase
ON PurchaseDetails
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Products
    SET StockQty = StockQty + i.Quantity
    FROM Products p
    JOIN inserted i ON p.ProductID = i.ProductID;
END;
GO

--========================================================
-- 6. Sales (Invoices)
--========================================================
CREATE TABLE Invoices (
    ID_An INT IDENTITY(1,1) NOT NULL,
    InvoiceID AS ('IN' + RIGHT('000000' + CAST(ID_An AS VARCHAR(6)), 6)) PERSISTED PRIMARY KEY,
    CustomerID VARCHAR(8) NOT NULL FOREIGN KEY REFERENCES Customers(CustomerID),
    EmployeeID VARCHAR(8) NOT NULL FOREIGN KEY REFERENCES Users(UserID),
    CreatedAt DATETIME DEFAULT GETDATE(),
    PaymentMethod NVARCHAR(50) NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT N'Processing',
    TotalAmount BIGINT DEFAULT 0 CHECK (TotalAmount >= 0),
    AmountPaid BIGINT NOT NULL,
    ChangeAmount BIGINT NOT NULL,
    Note NVARCHAR(500) NULL,
    CONSTRAINT CK_Invoice_Amount CHECK (AmountPaid >= ChangeAmount)
);
GO

CREATE TABLE InvoiceDetails (
    InvoiceID VARCHAR(8) NOT NULL,
    ProductID VARCHAR(8) NOT NULL,
    Quantity INT NOT NULL CHECK (Quantity > 0),
    UnitPrice BIGINT NOT NULL CHECK (UnitPrice >= 0),
    LineTotal AS (Quantity * UnitPrice) PERSISTED,
    CONSTRAINT PK_InvoiceDetails PRIMARY KEY (InvoiceID, ProductID),
    CONSTRAINT FK_InvoiceDetails_Invoice FOREIGN KEY (InvoiceID) REFERENCES Invoices(InvoiceID) ON DELETE CASCADE,
    CONSTRAINT FK_InvoiceDetails_Product FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);
GO



--========================================================
-- 7. Triggers for Sales
--========================================================

-- Trigger 1: Reduce stock when selling
CREATE TRIGGER TR_DecreaseStock_OnSale
ON InvoiceDetails
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT i.ProductID,
           SUM(i.Quantity - ISNULL(d.Quantity, 0)) AS DiffQty
    INTO #TempChanges
    FROM inserted i
    LEFT JOIN deleted d ON i.InvoiceID = d.InvoiceID AND i.ProductID = d.ProductID
    GROUP BY i.ProductID;

    IF EXISTS (
        SELECT 1
        FROM Products p
        JOIN #TempChanges t ON p.ProductID = t.ProductID
        WHERE p.StockQty < t.DiffQty AND t.DiffQty > 0
    )
    BEGIN
        RAISERROR(N'Insufficient stock for one or more products.', 16, 1);
        ROLLBACK TRANSACTION;
        DROP TABLE #TempChanges;
        RETURN;
    END

    UPDATE Products
    SET StockQty = StockQty - t.DiffQty
    FROM Products p
    JOIN #TempChanges t ON p.ProductID = t.ProductID;

    DROP TABLE #TempChanges;
END;
GO

-- Trigger 2: Restore stock when deleting invoice detail
CREATE TRIGGER TR_RestoreStock_OnDelete
ON InvoiceDetails
FOR DELETE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Products
    SET StockQty = p.StockQty + d.Quantity
    FROM Products p
    JOIN deleted d ON p.ProductID = d.ProductID;
END;
GO

-- Trigger 3: Update total amount and change in invoice
CREATE TRIGGER TR_UpdateInvoiceTotals
ON InvoiceDetails
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        UPDATE Invoices
        SET TotalAmount = ISNULL((
            SELECT SUM(LineTotal)
            FROM InvoiceDetails
            WHERE InvoiceDetails.InvoiceID = Invoices.InvoiceID
        ), 0)
        WHERE InvoiceID IN (SELECT InvoiceID FROM inserted UNION SELECT InvoiceID FROM deleted);

        UPDATE Invoices
        SET ChangeAmount = AmountPaid - TotalAmount
        WHERE InvoiceID IN (SELECT InvoiceID FROM inserted UNION SELECT InvoiceID FROM deleted);

        IF EXISTS (
            SELECT 1 FROM Invoices
            WHERE ChangeAmount < 0
            AND InvoiceID IN (SELECT InvoiceID FROM inserted UNION SELECT InvoiceID FROM deleted)
        )
        BEGIN
            RAISERROR(N'Invalid update: total exceeds paid amount.', 16, 1);
            ROLLBACK TRANSACTION;
        END
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO

--========================================================
-- 8. Sample Data
--========================================================


SELECT 
    t.name AS TableName,
    c.name AS ConstraintName
FROM sys.key_constraints c
JOIN sys.tables t ON c.parent_object_id = t.object_id
WHERE t.name = 'Users' AND c.type = 'UQ';
GO



INSERT INTO Users (FullName, Email, PasswordHash, Phone, RoleID)
VALUES
(N'John Nguyen', 'john@gmail.com', HASHBYTES('SHA2_256', N'123Abc'), '0912345678', 2),
(N'Linda Tran', 'linda@gmail.com', HASHBYTES('SHA2_256', N'123Abc'), '0987654321', 2);
GO

insert into Users (FullName, Email, PasswordHash, Phone, RoleID)
values (N'haha', 'haha@gmail.com', HASHBYTES('SHA2_256', N'123Abc'), '0987654322', 2);
go

insert into Users (FullName, Email, PasswordHash, Phone, RoleID)
values (N'hihi', 'hihi@gmail.com', HASHBYTES('SHA2_256', N'123Abc'), '0987622432', 2);
go


insert into Users (FullName, Email, PasswordHash, Phone, RoleID)
values (N'haha', 'haha@gmail.com', HASHBYTES('SHA2_256', N'123Abc'), '0987654322', 2);
go


INSERT INTO Customers (FullName, Phone, Email, Address)
VALUES
(N'Anna Le', '0303123456', 'anna@gmail.com', N'123 Nguyen Hue, District 1, HCMC'),
(N'Michael Pham', '0404789123', 'michael@gmail.com', N'456 Le Loi, Go Vap, HCMC');
GO

INSERT INTO Products (CategoryID, ProductName, Description, CostPrice, SalePrice, StockQty)
VALUES
(1, N'Oak Dining Table', N'Solid oak wood, modern design', 6000000, 8500000, 20),
(2, N'3-Seater Fabric Sofa', N'Premium fabric with wooden legs', 4500000, 5800000, 15),
(3, N'3-Door MDF Wardrobe', N'Moisture-resistant MDF material', 3200000, 4500000, 30);
GO

INSERT INTO Invoices (CustomerID, EmployeeID, AmountPaid, ChangeAmount, Note)
VALUES
('CU000001', 'US000002', 15000000, 15000000, N'Delivery on weekend'),
('CU000002', 'US000002', 6000000, 6000000, N'Customer pickup');
GO

INSERT INTO InvoiceDetails (InvoiceID, ProductID, Quantity, UnitPrice)
VALUES
('IN000001', 'PR000001', 1, 8500000),
('IN000001', 'PR000002', 1, 5800000);
GO




--========================================================
-- ✅ End of Script
--========================================================



-- 1. Chuyển sang đúng database trong Connection String của bạn
USE FurnitureDB; 
GO

-- 2. Tạo bảng Categories
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Categories]') AND type in (N'U'))
BEGIN
    CREATE TABLE Categories (
        CategoryID INT IDENTITY(1,1) PRIMARY KEY,
        CategoryName NVARCHAR(100) NOT NULL
    );
    -- Thêm dữ liệu mẫu
    INSERT INTO Categories (CategoryName) VALUES (N'Laptop'), (N'Smartphone'), (N'Tablet'), (N'Accessories'), (N'Power bank');
END
GO

-- 3. Tạo bảng Products
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Products]') AND type in (N'U'))
BEGIN
    CREATE TABLE Products (
        ID_An INT IDENTITY(1,1) NOT NULL,
        
        -- Cột Mã Sản Phẩm tự động (VD: PR000001)
        ProductID AS ('PR' + RIGHT('000000' + CAST(ID_An AS VARCHAR(6)), 6)) PERSISTED PRIMARY KEY, 
        
        CategoryID INT FOREIGN KEY REFERENCES Categories(CategoryID),
        ProductName NVARCHAR(255) NOT NULL,
        Description NVARCHAR(500) NULL,
        ImagePath NVARCHAR(255) NULL,   
        
        CostPrice BIGINT NOT NULL DEFAULT 0,
        SalePrice BIGINT NOT NULL DEFAULT 0,
        StockQty INT NOT NULL DEFAULT 0,
        MinStockQty INT NOT NULL DEFAULT 5,
        CreatedAt DATETIME DEFAULT GETDATE()
    );
END
GO






USE [FurnitureDB]
GO

-- 1. Xóa bảng cũ nếu bị lỗi dở dang
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[InvoiceDetails]') AND type in (N'U'))
BEGIN
	DROP TABLE [dbo].[InvoiceDetails]
END
GO

-- 2. Tạo lại bảng với độ dài khớp với bảng cha (Thường là 50)
-- LƯU Ý: Hãy thay đổi varchar(50) thành nvarchar(50) hoặc int nếu bảng cha của bạn dùng kiểu đó.
CREATE TABLE [dbo].[InvoiceDetails](
	[InvoiceID] [varchar](50) NOT NULL, -- Sửa thành 50 (hoặc khớp với bảng Invoices)
	[ProductID] [varchar](50) NOT NULL, -- Sửa thành 50 (hoặc khớp với bảng Products)
	[Quantity] [int] NOT NULL,
	[UnitPrice] [bigint] NOT NULL,
	
	CONSTRAINT [PK_InvoiceDetails] PRIMARY KEY CLUSTERED 
	(
		[InvoiceID] ASC,
		[ProductID] ASC
	)
)
GO

-- 3. Tạo khóa ngoại (Giờ sẽ không còn lỗi nếu độ dài khớp nhau)
ALTER TABLE [dbo].[InvoiceDetails]  WITH CHECK ADD  CONSTRAINT [FK_InvoiceDetails_Invoices] FOREIGN KEY([InvoiceID])
REFERENCES [dbo].[Invoices] ([InvoiceID])
ON DELETE CASCADE
GO

ALTER TABLE [dbo].[InvoiceDetails] CHECK CONSTRAINT [FK_InvoiceDetails_Invoices]
GO

ALTER TABLE [dbo].[InvoiceDetails]  WITH CHECK ADD  CONSTRAINT [FK_InvoiceDetails_Products] FOREIGN KEY([ProductID])
REFERENCES [dbo].[Products] ([ProductID]) -- Lưu ý: Nếu bảng Product của bạn cột ID tên là 'ID' thì sửa chỗ này thành ([ID])
GO



USE FurnitureDB;
GO

--========================================================
-- 1. Tạo bảng Sales (Đơn hàng bán)
--========================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Sales]') AND type in (N'U'))
BEGIN
    CREATE TABLE Sales (
        ID_An INT IDENTITY(1,1) NOT NULL,
        
        -- Mã đơn hàng tự sinh (VD: SL000001)
        SaleID AS ('SL' + RIGHT('000000' + CAST(ID_An AS VARCHAR(6)), 6)) PERSISTED PRIMARY KEY,
        
        CustomerID VARCHAR(8) NOT NULL FOREIGN KEY REFERENCES Customers(CustomerID),
        EmployeeID VARCHAR(8) NOT NULL FOREIGN KEY REFERENCES Users(UserID),
        
        SaleDate DATETIME DEFAULT GETDATE(),
        Status NVARCHAR(30) NOT NULL DEFAULT N'Pending', -- Pending, Completed, Cancelled
        
        TotalAmount BIGINT DEFAULT 0 CHECK (TotalAmount >= 0),
        Note NVARCHAR(500) NULL
    );
END
GO

--========================================================
-- 2. Tạo bảng SaleDetails (Chi tiết đơn hàng bán)
--========================================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[SaleDetails]') AND type in (N'U'))
BEGIN
    CREATE TABLE SaleDetails (
        SaleID VARCHAR(8) NOT NULL,
        ProductID VARCHAR(8) NOT NULL,
        
        Quantity INT NOT NULL CHECK (Quantity > 0),
        UnitPrice BIGINT NOT NULL CHECK (UnitPrice >= 0),
        
        -- Thành tiền tự tính
        LineTotal AS (Quantity * UnitPrice) PERSISTED,
        
        CONSTRAINT PK_SaleDetails PRIMARY KEY (SaleID, ProductID),
        
        -- Khóa ngoại liên kết với bảng Sales
        CONSTRAINT FK_SaleDetails_Sales FOREIGN KEY (SaleID) 
            REFERENCES Sales(SaleID) ON DELETE CASCADE,
            
        -- Khóa ngoại liên kết với bảng Products
        CONSTRAINT FK_SaleDetails_Product FOREIGN KEY (ProductID) 
            REFERENCES Products(ProductID)
    );
END
GO

--========================================================
-- 3. Trigger cập nhật tồn kho khi bán hàng (Áp dụng cho bảng Sales)
--========================================================
CREATE OR ALTER TRIGGER TR_DecreaseStock_OnSaleOrder
ON SaleDetails
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Kiểm tra trạng thái đơn hàng (Tuỳ chọn: Nếu chỉ trừ kho khi đơn hàng đã xác nhận)
    -- Ở đây mặc định trừ kho ngay khi thêm chi tiết

    -- Tính toán số lượng thay đổi
    SELECT i.ProductID,
           SUM(i.Quantity - ISNULL(d.Quantity, 0)) AS DiffQty
    INTO #TempChanges
    FROM inserted i
    LEFT JOIN deleted d ON i.SaleID = d.SaleID AND i.ProductID = d.ProductID
    GROUP BY i.ProductID;

    -- Kiểm tra tồn kho có đủ không
    IF EXISTS (
        SELECT 1
        FROM Products p
        JOIN #TempChanges t ON p.ProductID = t.ProductID
        WHERE p.StockQty < t.DiffQty AND t.DiffQty > 0
    )
    BEGIN
        RAISERROR(N'Không đủ hàng trong kho để thực hiện giao dịch này.', 16, 1);
        ROLLBACK TRANSACTION;
        DROP TABLE #TempChanges;
        RETURN;
    END

    -- Cập nhật trừ kho
    UPDATE Products
    SET StockQty = StockQty - t.DiffQty
    FROM Products p
    JOIN #TempChanges t ON p.ProductID = t.ProductID;

    DROP TABLE #TempChanges;
END;
GO

--========================================================
-- 4. Trigger hoàn trả tồn kho khi xóa đơn hàng/chi tiết
--========================================================
CREATE OR ALTER TRIGGER TR_RestoreStock_OnDeleteSale
ON SaleDetails
FOR DELETE
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Products
    SET StockQty = p.StockQty + d.Quantity
    FROM Products p
    JOIN deleted d ON p.ProductID = d.ProductID;
END;
GO

--========================================================
-- 5. Trigger tự động tính tổng tiền cho bảng Sales
--========================================================
CREATE OR ALTER TRIGGER TR_UpdateSaleTotals
ON SaleDetails
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Cập nhật TotalAmount trong bảng Sales
    UPDATE Sales
    SET TotalAmount = ISNULL((
        SELECT SUM(LineTotal)
        FROM SaleDetails
        WHERE SaleDetails.SaleID = Sales.SaleID
    ), 0)
    WHERE SaleID IN (SELECT SaleID FROM inserted UNION SELECT SaleID FROM deleted);
END;
GO


-- Thêm cột SaleID vào bảng Invoices để liên kết
ALTER TABLE Invoices
ADD SaleID VARCHAR(8) NULL; -- Có thể NULL nếu là hóa đơn lẻ không qua đơn hàng
GO

ALTER TABLE Invoices
ADD CONSTRAINT FK_Invoices_Sales FOREIGN KEY (SaleID) REFERENCES Sales(SaleID);
GO