--========================================================
-- Drop existing database (if any)
--========================================================
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'FurnitureDB')
BEGIN
    ALTER DATABASE FurnitureDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE FurnitureDB;
END
GO


CREATE DATABASE FurnitureDB;
GO


USE master;
GO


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
(1, N'Administrator'),
(2, N'Sales Staff');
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


INSERT INTO Categories (CategoryName) VALUES (N'Laptop');
INSERT INTO Categories (CategoryName) VALUES (N'Smartphone');
INSERT INTO Categories (CategoryName) VALUES (N'Tablet');
INSERT INTO Categories (CategoryName) VALUES (N'Accessories');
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



USE FurnitureDB;
GO

DECLARE @ConstraintName NVARCHAR(255);

-- 1. Tìm tên ràng buộc Unique của cột Phone trong bảng Users
SELECT @ConstraintName = K.TABLE_NAME + '_' + K.COLUMN_NAME 
FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS AS C
JOIN INFORMATION_SCHEMA.KEY_COLUMN_USAGE AS K
ON C.TABLE_NAME = K.TABLE_NAME
AND C.CONSTRAINT_CATALOG = K.CONSTRAINT_CATALOG
AND C.CONSTRAINT_SCHEMA = K.CONSTRAINT_SCHEMA
AND C.CONSTRAINT_NAME = K.CONSTRAINT_NAME
WHERE C.CONSTRAINT_TYPE = 'UNIQUE'
AND K.TABLE_NAME = 'Users'
AND K.COLUMN_NAME = 'Phone';

-- Nếu không tìm thấy bằng cách trên (do tên ngẫu nhiên), dùng cách query sys.indexes
SELECT TOP 1 @ConstraintName = i.name
FROM sys.indexes i
JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
JOIN sys.columns c ON ic.object_id = c.object_id AND ic.column_id = c.column_id
WHERE i.is_unique_constraint = 1
AND OBJECT_NAME(i.object_id) = 'Users'
AND c.name = 'Phone';

-- 2. Thực hiện xóa nếu tìm thấy
IF @ConstraintName IS NOT NULL
BEGIN
    DECLARE @SQL NVARCHAR(MAX);
    SET @SQL = 'ALTER TABLE Users DROP CONSTRAINT ' + @ConstraintName;
    EXEC(@SQL);
    PRINT N'Đã xóa thành công ràng buộc: ' + @ConstraintName;
END
ELSE
BEGIN
    PRINT N'Không tìm thấy ràng buộc Unique nào trên cột Phone (hoặc đã xóa rồi).';
END
GO