-- =============================================
-- BÀI 5.2: BẢNG TÍNH TIỀN DỊCH VỤ VÀ CHIẾT KHẤU ĐƠN HÀNG
-- Sinh viên: Đỗ Việt Hoàng - MSV: 24810310199
-- =============================================

CREATE DATABASE MedicalServiceBillingDB;
GO

USE MedicalServiceBillingDB;
GO

CREATE TABLE MedicalServices (
    ServiceId NVARCHAR(20) PRIMARY KEY,
    CategoryName NVARCHAR(100) NOT NULL,
    ServiceName NVARCHAR(200) NOT NULL,
    UnitPrice DECIMAL(18, 0) NOT NULL CHECK (UnitPrice >= 0)
);
GO

INSERT INTO MedicalServices (ServiceId, CategoryName, ServiceName, UnitPrice)
VALUES
(N'KB01', N'Khám bệnh', N'Khám tổng quát nội khoa', 200000),
(N'KB02', N'Khám bệnh', N'Khám chuyên khoa Tai - Mũi - Họng', 250000),
(N'KB03', N'Khám bệnh', N'Khám tim mạch chuyên sâu', 350000),
(N'KB04', N'Khám bệnh', N'Khám răng hàm mặt định kỳ', 180000),
(N'XN01', N'Xét nghiệm', N'Xét nghiệm tổng phân tích máu (CBC)', 150000),
(N'XN02', N'Xét nghiệm', N'Xét nghiệm sinh hóa gan - thận', 420000),
(N'XN03', N'Xét nghiệm', N'Xét nghiệm đường huyết & mỡ máu', 280000),
(N'XQ01', N'Chụp X-Quang', N'Chụp X-Quang tim phổi thẳng', 220000),
(N'XQ02', N'Chụp X-Quang', N'Chụp X-Quang cột sống cổ / thắt lưng', 320000),
(N'XQ03', N'Chụp X-Quang', N'Chụp X-Quang khớp gối kỹ thuật số', 260000),
(N'VX01', N'Vắc-xin', N'Tiêm vắc-xin Cúm mùa tứ giá', 350000),
(N'VX02', N'Vắc-xin', N'Tiêm vắc-xin Viêm gan B (Engerix-B)', 240000),
(N'VX03', N'Vắc-xin', N'Tiêm vắc-xin Phế cầu 13 (Prevenar 13)', 1290000);
GO
