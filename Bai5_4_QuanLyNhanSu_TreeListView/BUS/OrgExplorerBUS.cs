using OrgExplorer.DAL;
using OrgExplorer.DTO;

namespace OrgExplorer.BUS
{
    public class OrgExplorerBUS
    {
        private readonly OrgExplorerDAL _dal = new();

        public List<OrgNodeDTO> GetOrgHierarchy() => _dal.GetOrgNodes();

        public List<EmployeeDTO> GetEmployeesByNode(OrgNodeDTO node)
        {
            var all = _dal.GetAllEmployees();
            return node.NodeLevel switch
            {
                0 => all,
                1 => all.Where(e => string.Equals(e.DepartmentNodeId, node.NodeId, StringComparison.OrdinalIgnoreCase)).ToList(),
                _ => all.Where(e => string.Equals(e.TeamNodeId, node.NodeId, StringComparison.OrdinalIgnoreCase)).ToList()
            };
        }
    }
}
