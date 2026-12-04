using OrgExplorer.DTO;

namespace OrgExplorer.DAL
{
    public class OrgExplorerDAL
    {
        private static readonly List<OrgNodeDTO> OrgNodes = new()
        {
            new OrgNodeDTO { NodeId = "COMP", ParentNodeId = null, NodeName = "Công ty Công nghệ AutoTech", NodeLevel = 0 },

            new OrgNodeDTO { NodeId = "PB-KT", ParentNodeId = "COMP", NodeName = "Phòng Kỹ thuật Phần mềm", NodeLevel = 1 },
            new OrgNodeDTO { NodeId = "PB-KD", ParentNodeId = "COMP", NodeName = "Phòng Kinh doanh", NodeLevel = 1 },
            new OrgNodeDTO { NodeId = "PB-NS", ParentNodeId = "COMP", NodeName = "Phòng Nhân sự & Hành chính", NodeLevel = 1 },

            new OrgNodeDTO { NodeId = "N-NET", ParentNodeId = "PB-KT", NodeName = "Nhóm .NET WinForms", NodeLevel = 2 },
            new OrgNodeDTO { NodeId = "N-QA", ParentNodeId = "PB-KT", NodeName = "Nhóm Kiểm thử QA", NodeLevel = 2 },
            new OrgNodeDTO { NodeId = "N-B2B", ParentNodeId = "PB-KD", NodeName = "Nhóm Khách hàng Doanh nghiệp", NodeLevel = 2 },
            new OrgNodeDTO { NodeId = "N-CSKH", ParentNodeId = "PB-KD", NodeName = "Nhóm Chăm sóc Khách hàng", NodeLevel = 2 },
            new OrgNodeDTO { NodeId = "N-TD", ParentNodeId = "PB-NS", NodeName = "Nhóm Tuyển dụng", NodeLevel = 2 },
            new OrgNodeDTO { NodeId = "N-KT", ParentNodeId = "PB-NS", NodeName = "Nhóm Kế toán - Tiền lương", NodeLevel = 2 }
        };

        private static readonly List<EmployeeDTO> Employees = new()
        {
            new EmployeeDTO { EmployeeId = "NV001", FullName = "Đỗ Việt Hoàng", Position = "Trưởng nhóm .NET", HireDate = new DateTime(2023, 3, 15), DepartmentNodeId = "PB-KT", TeamNodeId = "N-NET", UnitName = "Nhóm .NET WinForms" },
            new EmployeeDTO { EmployeeId = "NV002", FullName = "Nguyễn Minh Tuấn", Position = "Lập trình viên C# Senior", HireDate = new DateTime(2023, 8, 1), DepartmentNodeId = "PB-KT", TeamNodeId = "N-NET", UnitName = "Nhóm .NET WinForms" },
            new EmployeeDTO { EmployeeId = "NV003", FullName = "Trần Thu Hà", Position = "Lập trình viên WinForms", HireDate = new DateTime(2024, 2, 10), DepartmentNodeId = "PB-KT", TeamNodeId = "N-NET", UnitName = "Nhóm .NET WinForms" },
            new EmployeeDTO { EmployeeId = "NV004", FullName = "Lê Quang Huy", Position = "Kỹ sư Kiểm thử QA", HireDate = new DateTime(2023, 11, 20), DepartmentNodeId = "PB-KT", TeamNodeId = "N-QA", UnitName = "Nhóm Kiểm thử QA" },
            new EmployeeDTO { EmployeeId = "NV005", FullName = "Phạm Mai Anh", Position = "Chuyên viên QA Automation", HireDate = new DateTime(2024, 5, 12), DepartmentNodeId = "PB-KT", TeamNodeId = "N-QA", UnitName = "Nhóm Kiểm thử QA" },
            new EmployeeDTO { EmployeeId = "NV006", FullName = "Hoàng Quốc Bảo", Position = "Trưởng phòng Kinh doanh", HireDate = new DateTime(2022, 4, 1), DepartmentNodeId = "PB-KD", TeamNodeId = "N-B2B", UnitName = "Nhóm Khách hàng Doanh nghiệp" },
            new EmployeeDTO { EmployeeId = "NV007", FullName = "Vũ Ngọc Linh", Position = "Chuyên viên Kinh doanh B2B", HireDate = new DateTime(2024, 1, 18), DepartmentNodeId = "PB-KD", TeamNodeId = "N-B2B", UnitName = "Nhóm Khách hàng Doanh nghiệp" },
            new EmployeeDTO { EmployeeId = "NV008", FullName = "Bùi Phương Thảo", Position = "Chuyên viên CSKH", HireDate = new DateTime(2024, 6, 3), DepartmentNodeId = "PB-KD", TeamNodeId = "N-CSKH", UnitName = "Nhóm Chăm sóc Khách hàng" },
            new EmployeeDTO { EmployeeId = "NV009", FullName = "Đặng Hải Nam", Position = "Chuyên viên Tuyển dụng IT", HireDate = new DateTime(2023, 7, 5), DepartmentNodeId = "PB-NS", TeamNodeId = "N-TD", UnitName = "Nhóm Tuyển dụng" },
            new EmployeeDTO { EmployeeId = "NV010", FullName = "Ngô Lan Hương", Position = "Kế toán tổng hợp", HireDate = new DateTime(2022, 9, 12), DepartmentNodeId = "PB-NS", TeamNodeId = "N-KT", UnitName = "Nhóm Kế toán - Tiền lương" }
        };

        public List<OrgNodeDTO> GetOrgNodes() => OrgNodes.ToList();

        public List<EmployeeDTO> GetAllEmployees() => Employees.ToList();
    }
}
