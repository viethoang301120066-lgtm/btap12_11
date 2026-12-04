-- =============================================
-- BÀI 5.4: QUẢN LÝ PHÒNG BAN & NHÂN SỰ CHUYÊN NGHIỆP (TREEVIEW & LISTVIEW)
-- Sinh viên: Đỗ Việt Hoàng - MSV: 24810310199
-- =============================================

CREATE DATABASE OrgExplorerDB;
GO

USE OrgExplorerDB;
GO

CREATE TABLE OrgNodes (
    NodeId NVARCHAR(20) PRIMARY KEY,
    ParentNodeId NVARCHAR(20) NULL,
    NodeName NVARCHAR(150) NOT NULL,
    NodeLevel INT NOT NULL -- 0: Công ty, 1: Phòng ban, 2: Nhóm
);
GO

CREATE TABLE Employees (
    EmployeeId NVARCHAR(20) PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    Position NVARCHAR(100) NOT NULL,
    HireDate DATE NOT NULL,
    DepartmentNodeId NVARCHAR(20) NOT NULL,
    TeamNodeId NVARCHAR(20) NOT NULL
);
GO

INSERT INTO OrgNodes (NodeId, ParentNodeId, NodeName, NodeLevel)
VALUES
(N'COMP', NULL, N'Công ty Công nghệ AutoTech', 0),
(N'PB-KT', N'COMP', N'Phòng Kỹ thuật Phần mềm', 1),
(N'PB-KD', N'COMP', N'Phòng Kinh doanh', 1),
(N'PB-NS', N'COMP', N'Phòng Nhân sự & Hành chính', 1),
(N'N-NET', N'PB-KT', N'Nhóm .NET WinForms', 2),
(N'N-QA', N'PB-KT', N'Nhóm Kiểm thử QA', 2),
(N'N-B2B', N'PB-KD', N'Nhóm Khách hàng Doanh nghiệp', 2),
(N'N-CSKH', N'PB-KD', N'Nhóm Chăm sóc Khách hàng', 2),
(N'N-TD', N'PB-NS', N'Nhóm Tuyển dụng', 2),
(N'N-KT', N'PB-NS', N'Nhóm Kế toán - Tiền lương', 2);
GO

INSERT INTO Employees (EmployeeId, FullName, Position, HireDate, DepartmentNodeId, TeamNodeId)
VALUES
(N'NV001', N'Đỗ Việt Hoàng', N'Trưởng nhóm .NET', '2023-03-15', N'PB-KT', N'N-NET'),
(N'NV002', N'Nguyễn Minh Tuấn', N'Lập trình viên C# Senior', '2023-08-01', N'PB-KT', N'N-NET'),
(N'NV003', N'Trần Thu Hà', N'Lập trình viên WinForms', '2024-02-10', N'PB-KT', N'N-NET'),
(N'NV004', N'Lê Quang Huy', N'Kỹ sư Kiểm thử QA', '2023-11-20', N'PB-KT', N'N-QA'),
(N'NV005', N'Phạm Mai Anh', N'Chuyên viên QA Automation', '2024-05-12', N'PB-KT', N'N-QA'),
(N'NV006', N'Hoàng Quốc Bảo', N'Trưởng phòng Kinh doanh', '2022-04-01', N'PB-KD', N'N-B2B'),
(N'NV007', N'Vũ Ngọc Linh', N'Chuyên viên Kinh doanh B2B', '2024-01-18', N'PB-KD', N'N-B2B'),
(N'NV008', N'Bùi Phương Thảo', N'Chuyên viên CSKH', '2024-06-03', N'PB-KD', N'N-CSKH'),
(N'NV009', N'Đặng Hải Nam', N'Chuyên viên Tuyển dụng IT', '2023-07-05', N'PB-NS', N'N-TD'),
(N'NV010', N'Ngô Lan Hương', N'Kế toán tổng hợp', '2022-09-12', N'PB-NS', N'N-KT');
GO
