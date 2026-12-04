-- =============================================
-- BÀI 5.1: FORM ĐĂNG KÝ TÀI KHOẢN & BẮT LỖI GIAO DIỆN (ERRORPROVIDER)
-- Sinh viên: Đỗ Việt Hoàng - MSV: 24810310199
-- =============================================

CREATE DATABASE UserRegistrationDB;
GO

USE UserRegistrationDB;
GO

CREATE TABLE Accounts (
    AccountId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(200) NOT NULL,
    BirthDate DATE NOT NULL,
    Gender NVARCHAR(20) NOT NULL,
    AcceptedTerms BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO
