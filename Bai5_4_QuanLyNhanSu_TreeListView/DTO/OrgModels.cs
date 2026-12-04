namespace OrgExplorer.DTO
{
    public class OrgNodeDTO
    {
        public string NodeId { get; set; } = string.Empty;
        public string? ParentNodeId { get; set; }
        public string NodeName { get; set; } = string.Empty;
        public int NodeLevel { get; set; } // 0: Công ty, 1: Phòng ban, 2: Nhóm
    }

    public class EmployeeDTO
    {
        public string EmployeeId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public string DepartmentNodeId { get; set; } = string.Empty;
        public string TeamNodeId { get; set; } = string.Empty;
        public string UnitName { get; set; } = string.Empty;
    }
}
