-- =============================================
-- BÀI 5.3: QUẢN LÝ DANH SÁCH SẢN PHẨM TRONG BỘ NHỚ (DATAGRIDVIEW)
-- Sinh viên: Đỗ Việt Hoàng - MSV: 24810310199
-- =============================================

CREATE DATABASE InMemoryProductDB;
GO

USE InMemoryProductDB;
GO

CREATE TABLE Products (
    ProductId NVARCHAR(20) PRIMARY KEY,
    ProductName NVARCHAR(200) NOT NULL,
    UnitPrice DECIMAL(18, 0) NOT NULL CHECK (UnitPrice >= 0),
    Quantity INT NOT NULL CHECK (Quantity >= 0),
    Category NVARCHAR(100) NOT NULL
);
GO

INSERT INTO Products (ProductId, ProductName, UnitPrice, Quantity, Category)
VALUES
(N'SP01', N'Laptop Lenovo ThinkPad X1 Carbon', 32500000, 8, N'Laptop'),
(N'SP02', N'Điện thoại Samsung Galaxy S24', 19990000, 15, N'Điện thoại'),
(N'SP03', N'Màn hình Dell UltraSharp U2724D', 11490000, 12, N'Màn hình'),
(N'SP04', N'Chuột Logitech G502 X Plus', 3190000, 25, N'Phụ kiện'),
(N'SP05', N'Ổ cứng di động WD My Passport 2TB', 2150000, 30, N'Lưu trữ');
GO
