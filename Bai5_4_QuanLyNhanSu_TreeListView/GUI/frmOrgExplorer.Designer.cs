namespace OrgExplorer.GUI
{
    partial class frmOrgExplorer
    {
        private System.ComponentModel.IContainer components = null!;

        private TableLayoutPanel tlpRoot = null!;
        private TableLayoutPanel tlpHeader = null!;
        private Label lblTitle = null!;
        private Label lblStudent = null!;

        private TableLayoutPanel tlpToolbar = null!;
        private Label lblPathCaption = null!;
        private Label lblCurrentNodePath = null!;
        private Label lblViewMode = null!;
        private ComboBox cboViewMode = null!;

        private SplitContainer splitMain = null!;
        private GroupBox grpTree = null!;
        private TreeView tvDepartments = null!;
        private GroupBox grpList = null!;
        private ListView lsvEmployees = null!;

        private ImageList imgTreeIcons = null!;
        private ImageList imgListSmall = null!;
        private ImageList imgListLarge = null!;

        private StatusStrip statusStrip = null!;
        private ToolStripStatusLabel lblEmployeeCount = null!;
        private ToolStripStatusLabel lblInfo = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            tlpRoot = new TableLayoutPanel();
            tlpHeader = new TableLayoutPanel();
            lblTitle = new Label();
            lblStudent = new Label();

            tlpToolbar = new TableLayoutPanel();
            lblPathCaption = new Label();
            lblCurrentNodePath = new Label();
            lblViewMode = new Label();
            cboViewMode = new ComboBox();

            splitMain = new SplitContainer();
            grpTree = new GroupBox();
            tvDepartments = new TreeView();
            grpList = new GroupBox();
            lsvEmployees = new ListView();

            imgTreeIcons = new ImageList(components);
            imgListSmall = new ImageList(components);
            imgListLarge = new ImageList(components);

            statusStrip = new StatusStrip();
            lblEmployeeCount = new ToolStripStatusLabel();
            lblInfo = new ToolStripStatusLabel();

            tlpRoot.SuspendLayout();
            tlpHeader.SuspendLayout();
            tlpToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            grpTree.SuspendLayout();
            grpList.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();

            // ImageLists
            imgTreeIcons.ColorDepth = ColorDepth.Depth32Bit;
            imgTreeIcons.ImageSize = new Size(18, 18);

            imgListSmall.ColorDepth = ColorDepth.Depth32Bit;
            imgListSmall.ImageSize = new Size(18, 18);

            imgListLarge.ColorDepth = ColorDepth.Depth32Bit;
            imgListLarge.ImageSize = new Size(48, 48);

            // tlpRoot
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Padding = new Padding(10, 8, 10, 8);
            tlpRoot.RowCount = 3;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // tlpHeader
            tlpHeader.AutoSize = true;
            tlpHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpHeader.ColumnCount = 1;
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.Dock = DockStyle.Fill;
            tlpHeader.Margin = new Padding(0, 0, 0, 6);
            tlpHeader.RowCount = 2;
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Text = "TRÌNH QUẢN LÝ PHÒNG BAN & NHÂN SỰ CHUYÊN NGHIỆP (TREEVIEW & LISTVIEW)";
            lblTitle.UseMnemonic = false;
            tlpHeader.Controls.Add(lblTitle, 0, 0);

            lblStudent.AutoSize = true;
            lblStudent.Font = new Font("Segoe UI", 9F);
            lblStudent.Text = "Sinh viên: Đỗ Việt Hoàng - MSV: 24810310199 | Bài 5.4";
            tlpHeader.Controls.Add(lblStudent, 0, 1);

            tlpRoot.Controls.Add(tlpHeader, 0, 0);

            // tlpToolbar
            tlpToolbar.AutoSize = true;
            tlpToolbar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpToolbar.ColumnCount = 4;
            tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpToolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155F));
            tlpToolbar.Dock = DockStyle.Fill;
            tlpToolbar.Margin = new Padding(0, 0, 0, 6);
            tlpToolbar.RowCount = 1;
            tlpToolbar.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblPathCaption.Anchor = AnchorStyles.Left;
            lblPathCaption.AutoSize = true;
            lblPathCaption.Margin = new Padding(0, 4, 6, 4);
            lblPathCaption.Text = "Đơn vị đang chọn:";
            tlpToolbar.Controls.Add(lblPathCaption, 0, 0);

            lblCurrentNodePath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            lblCurrentNodePath.AutoEllipsis = true;
            lblCurrentNodePath.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblCurrentNodePath.Margin = new Padding(0, 4, 12, 4);
            lblCurrentNodePath.Text = "Công ty Công nghệ AutoTech";
            lblCurrentNodePath.UseMnemonic = false;
            tlpToolbar.Controls.Add(lblCurrentNodePath, 1, 0);

            lblViewMode.Anchor = AnchorStyles.Right;
            lblViewMode.AutoSize = true;
            lblViewMode.Margin = new Padding(0, 4, 8, 4);
            lblViewMode.Text = "Chế độ hiển thị ListView:";
            tlpToolbar.Controls.Add(lblViewMode, 2, 0);

            cboViewMode.Dock = DockStyle.Fill;
            cboViewMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cboViewMode.Name = "cboViewMode";
            cboViewMode.Items.AddRange(new object[]
            {
                "Details",
                "LargeIcon",
                "SmallIcon",
                "Tile",
                "List"
            });
            cboViewMode.SelectedIndexChanged += CboViewMode_SelectedIndexChanged;
            tlpToolbar.Controls.Add(cboViewMode, 3, 0);

            tlpRoot.Controls.Add(tlpToolbar, 0, 1);

            // splitMain
            splitMain.Dock = DockStyle.Fill;
            splitMain.Margin = new Padding(0);
            splitMain.Name = "splitMain";

            // Left: TreeView
            grpTree.Dock = DockStyle.Fill;
            grpTree.Padding = new Padding(6);
            grpTree.Text = "Cơ cấu tổ chức (TreeView)";

            tvDepartments.Dock = DockStyle.Fill;
            tvDepartments.FullRowSelect = true;
            tvDepartments.HideSelection = false;
            tvDepartments.ImageList = imgTreeIcons;
            tvDepartments.ItemHeight = 24;
            tvDepartments.Name = "tvDepartments";
            tvDepartments.AfterSelect += TvDepartments_AfterSelect;
            grpTree.Controls.Add(tvDepartments);
            splitMain.Panel1.Padding = new Padding(0, 0, 4, 0);
            splitMain.Panel1.Controls.Add(grpTree);

            // Right: ListView
            grpList.Dock = DockStyle.Fill;
            grpList.Padding = new Padding(6);
            grpList.Text = "Danh sách nhân viên";

            lsvEmployees.Dock = DockStyle.Fill;
            lsvEmployees.FullRowSelect = true;
            lsvEmployees.GridLines = true;
            lsvEmployees.LargeImageList = imgListLarge;
            lsvEmployees.Name = "lsvEmployees";
            lsvEmployees.SmallImageList = imgListSmall;
            lsvEmployees.View = View.Details;
            grpList.Controls.Add(lsvEmployees);
            splitMain.Panel2.Padding = new Padding(4, 0, 0, 0);
            splitMain.Panel2.Controls.Add(grpList);

            tlpRoot.Controls.Add(splitMain, 0, 2);

            // statusStrip
            statusStrip.Font = new Font("Segoe UI", 9F);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblEmployeeCount, lblInfo });
            lblEmployeeCount.BorderSides = ToolStripStatusLabelBorderSides.Right;
            lblEmployeeCount.Text = "Số lượng nhân viên hiển thị: 0";
            lblInfo.Spring = true;
            lblInfo.TextAlign = ContentAlignment.MiddleRight;
            lblInfo.Text = "Bài 5.4 - Đỗ Việt Hoàng (24810310199)";

            // frmOrgExplorer
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 660);
            Controls.Add(tlpRoot);
            Controls.Add(statusStrip);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(860, 520);
            Name = "frmOrgExplorer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài 5.4: Trình Quản lý Tổ chức & Nhân sự (TreeView & ListView) - Đỗ Việt Hoàng (24810310199)";
            Load += FrmOrgExplorer_Load;

            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            tlpToolbar.ResumeLayout(false);
            tlpToolbar.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            grpTree.ResumeLayout(false);
            grpList.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
