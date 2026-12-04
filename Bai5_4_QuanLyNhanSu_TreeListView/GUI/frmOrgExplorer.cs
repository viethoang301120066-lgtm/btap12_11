using System.Drawing.Drawing2D;
using OrgExplorer.BUS;
using OrgExplorer.DTO;

namespace OrgExplorer.GUI
{
    public partial class frmOrgExplorer : Form
    {
        private readonly OrgExplorerBUS _bus = new();

        public frmOrgExplorer()
        {
            InitializeComponent();
        }

        private void FrmOrgExplorer_Load(object? sender, EventArgs e)
        {
            InitializeImageLists();
            ConfigureListViewColumns();
            PopulateDepartmentTree();

            splitMain.Panel1MinSize = 230;
            splitMain.Panel2MinSize = 480;
            int targetSplit = Math.Clamp((int)(splitMain.Width * 0.27), splitMain.Panel1MinSize, splitMain.Width - splitMain.Panel2MinSize);
            splitMain.SplitterDistance = targetSplit;

            cboViewMode.SelectedIndex = 0; // Details
        }

        private void InitializeImageLists()
        {
            imgTreeIcons.Images.Clear();
            imgTreeIcons.Images.Add("company", DrawNodeIcon(18, "C", false));
            imgTreeIcons.Images.Add("department", DrawNodeIcon(18, "P", false));
            imgTreeIcons.Images.Add("team", DrawNodeIcon(18, "N", false));

            imgListSmall.Images.Clear();
            imgListSmall.Images.Add("employee", DrawEmployeeIcon(18));

            imgListLarge.Images.Clear();
            imgListLarge.Images.Add("employee", DrawEmployeeIcon(48));
        }

        private static Bitmap DrawNodeIcon(int size, string letter, bool filled)
        {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);
            using var pen = new Pen(Color.FromArgb(65, 65, 65), 1.4F);
            if (filled)
            {
                using var brush = new SolidBrush(Color.FromArgb(230, 230, 230));
                g.FillRectangle(brush, 1, 2, size - 3, size - 4);
            }
            g.DrawRectangle(pen, 1, 2, size - 3, size - 4);
            using var font = new Font("Segoe UI", 8F, FontStyle.Bold);
            using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(letter, font, Brushes.Black, new RectangleF(1, 2, size - 2, size - 3), sf);
            return bmp;
        }

        private static Bitmap DrawEmployeeIcon(int size)
        {
            var bmp = new Bitmap(size, size);
            using var g = Graphics.FromImage(bmp);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            using var pen = new Pen(Color.FromArgb(55, 55, 55), size >= 32 ? 2.2F : 1.3F);
            using var fill = new SolidBrush(Color.FromArgb(235, 235, 235));

            // Avatar silhouette (head + shoulders)
            float headSize = size * 0.36f;
            float headX = (size - headSize) / 2f;
            float headY = size * 0.12f;
            g.FillEllipse(fill, headX, headY, headSize, headSize);
            g.DrawEllipse(pen, headX, headY, headSize, headSize);

            float bodyW = size * 0.68f;
            float bodyH = size * 0.38f;
            float bodyX = (size - bodyW) / 2f;
            float bodyY = headY + headSize + (size * 0.08f);
            g.FillPie(fill, bodyX, bodyY, bodyW, bodyH * 1.8f, 180, 180);
            g.DrawArc(pen, bodyX, bodyY, bodyW, bodyH * 1.8f, 180, 180);
            g.DrawLine(pen, bodyX, bodyY + bodyH * 0.9f, bodyX + bodyW, bodyY + bodyH * 0.9f);

            return bmp;
        }

        private void ConfigureListViewColumns()
        {
            lsvEmployees.Columns.Clear();
            lsvEmployees.Columns.Add("Mã NV", 84);
            lsvEmployees.Columns.Add("Họ Tên", 168);
            lsvEmployees.Columns.Add("Chức vụ", 225);
            lsvEmployees.Columns.Add("Ngày vào làm", 118);
            lsvEmployees.Columns.Add("Đơn vị / Nhóm", 275);
        }

        private void PopulateDepartmentTree()
        {
            tvDepartments.Nodes.Clear();
            var allNodes = _bus.GetOrgHierarchy();
            var nodeMap = new Dictionary<string, TreeNode>(StringComparer.OrdinalIgnoreCase);

            foreach (var dto in allNodes.OrderBy(n => n.NodeLevel))
            {
                string iconKey = dto.NodeLevel switch
                {
                    0 => "company",
                    1 => "department",
                    _ => "team"
                };

                var treeNode = new TreeNode(dto.NodeName)
                {
                    Tag = dto,
                    ImageKey = iconKey,
                    SelectedImageKey = iconKey
                };

                if (string.IsNullOrWhiteSpace(dto.ParentNodeId))
                {
                    tvDepartments.Nodes.Add(treeNode);
                }
                else if (nodeMap.TryGetValue(dto.ParentNodeId, out TreeNode? parentNode))
                {
                    parentNode.Nodes.Add(treeNode);
                }

                nodeMap[dto.NodeId] = treeNode;
            }

            tvDepartments.ExpandAll();
            if (tvDepartments.Nodes.Count > 0)
            {
                tvDepartments.SelectedNode = tvDepartments.Nodes[0];
            }
        }

        private void TvDepartments_AfterSelect(object? sender, TreeViewEventArgs e)
        {
            if (e.Node?.Tag is not OrgNodeDTO selectedOrg)
            {
                return;
            }

            lblCurrentNodePath.Text = e.Node.FullPath.Replace("\\", "  >  ");
            LoadEmployeesToListView(selectedOrg);
        }

        private void LoadEmployeesToListView(OrgNodeDTO node)
        {
            var employees = _bus.GetEmployeesByNode(node);
            lsvEmployees.BeginUpdate();
            try
            {
                lsvEmployees.Items.Clear();
                foreach (var emp in employees)
                {
                    var item = new ListViewItem(emp.EmployeeId, "employee");
                    item.SubItems.Add(emp.FullName);
                    item.SubItems.Add(emp.Position);
                    item.SubItems.Add(emp.HireDate.ToString("dd/MM/yyyy"));
                    item.SubItems.Add(emp.UnitName);
                    item.Tag = emp;
                    lsvEmployees.Items.Add(item);
                }
            }
            finally
            {
                lsvEmployees.EndUpdate();
            }

            lblEmployeeCount.Text = $"Số lượng nhân viên hiển thị: {employees.Count}";
        }

        private void CboViewMode_SelectedIndexChanged(object? sender, EventArgs e)
        {
            string mode = cboViewMode.SelectedItem?.ToString() ?? "Details";
            lsvEmployees.View = mode switch
            {
                "LargeIcon" => View.LargeIcon,
                "SmallIcon" => View.SmallIcon,
                "Tile" => View.Tile,
                "List" => View.List,
                _ => View.Details
            };

            if (lsvEmployees.View == View.Tile)
            {
                lsvEmployees.TileSize = new Size(260, 62);
            }
        }
    }
}
