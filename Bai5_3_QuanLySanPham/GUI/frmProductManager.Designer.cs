namespace ProductMemory.GUI
{
    partial class frmProductManager
    {
        private System.ComponentModel.IContainer components = null!;

        private TableLayoutPanel tlpRoot = null!;
        private TableLayoutPanel tlpHeader = null!;
        private Label lblTitle = null!;
        private Label lblStudent = null!;

        private GroupBox grpProductInfo = null!;
        private TableLayoutPanel tlpProductInfo = null!;
        private Label lblProductId = null!;
        private TextBox txtProductId = null!;
        private Label lblProductName = null!;
        private TextBox txtProductName = null!;
        private Label lblUnitPrice = null!;
        private TextBox txtUnitPrice = null!;
        private Label lblQuantity = null!;
        private NumericUpDown numQuantity = null!;
        private Label lblCategory = null!;
        private ComboBox cboCategory = null!;

        private GroupBox grpFunctions = null!;
        private TableLayoutPanel tlpFunctions = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
        private Label lblSearch = null!;
        private TextBox txtSearch = null!;
        private Button btnSearch = null!;
        private Button btnShowAll = null!;

        private GroupBox grpGrid = null!;
        private DataGridView dgvProducts = null!;

        private StatusStrip statusStrip = null!;
        private ToolStripStatusLabel lblTotal = null!;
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

            grpProductInfo = new GroupBox();
            tlpProductInfo = new TableLayoutPanel();
            lblProductId = new Label();
            txtProductId = new TextBox();
            lblProductName = new Label();
            txtProductName = new TextBox();
            lblUnitPrice = new Label();
            txtUnitPrice = new TextBox();
            lblQuantity = new Label();
            numQuantity = new NumericUpDown();
            lblCategory = new Label();
            cboCategory = new ComboBox();

            grpFunctions = new GroupBox();
            tlpFunctions = new TableLayoutPanel();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnShowAll = new Button();

            grpGrid = new GroupBox();
            dgvProducts = new DataGridView();

            statusStrip = new StatusStrip();
            lblTotal = new ToolStripStatusLabel();
            lblInfo = new ToolStripStatusLabel();

            tlpRoot.SuspendLayout();
            tlpHeader.SuspendLayout();
            grpProductInfo.SuspendLayout();
            tlpProductInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            grpFunctions.SuspendLayout();
            tlpFunctions.SuspendLayout();
            grpGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();

            // tlpRoot
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Padding = new Padding(12, 8, 12, 8);
            tlpRoot.RowCount = 4;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // tlpHeader
            tlpHeader.AutoSize = true;
            tlpHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpHeader.ColumnCount = 1;
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.Dock = DockStyle.Fill;
            tlpHeader.Margin = new Padding(0, 0, 0, 8);
            tlpHeader.RowCount = 2;
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTitle.Text = "QUẢN LÝ DANH SÁCH SẢN PHẨM TRONG BỘ NHỚ (LIST<PRODUCT> & DATAGRIDVIEW)";
            lblTitle.UseMnemonic = false;
            tlpHeader.Controls.Add(lblTitle, 0, 0);

            lblStudent.AutoSize = true;
            lblStudent.Font = new Font("Segoe UI", 9F);
            lblStudent.Text = "Sinh viên: Đỗ Việt Hoàng - MSV: 24810310199 | Bài 5.3";
            tlpHeader.Controls.Add(lblStudent, 0, 1);

            tlpRoot.Controls.Add(tlpHeader, 0, 0);

            // grpProductInfo (3-pair compact grid)
            grpProductInfo.AutoSize = true;
            grpProductInfo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpProductInfo.Dock = DockStyle.Fill;
            grpProductInfo.Margin = new Padding(0, 0, 0, 8);
            grpProductInfo.Padding = new Padding(10, 6, 10, 8);
            grpProductInfo.Text = "Thông tin sản phẩm";

            tlpProductInfo.AutoSize = true;
            tlpProductInfo.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpProductInfo.ColumnCount = 6;
            tlpProductInfo.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpProductInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpProductInfo.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpProductInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpProductInfo.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpProductInfo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpProductInfo.Dock = DockStyle.Fill;
            tlpProductInfo.RowCount = 2;
            tlpProductInfo.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpProductInfo.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblProductId.Anchor = AnchorStyles.Left;
            lblProductId.AutoSize = true;
            lblProductId.Margin = new Padding(0, 5, 8, 5);
            lblProductId.Text = "Mã SP:";
            tlpProductInfo.Controls.Add(lblProductId, 0, 0);

            txtProductId.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtProductId.Margin = new Padding(0, 3, 14, 5);
            txtProductId.PlaceholderText = "VD: SP06";
            tlpProductInfo.Controls.Add(txtProductId, 1, 0);

            lblProductName.Anchor = AnchorStyles.Left;
            lblProductName.AutoSize = true;
            lblProductName.Margin = new Padding(0, 5, 8, 5);
            lblProductName.Text = "Tên SP:";
            tlpProductInfo.Controls.Add(lblProductName, 2, 0);

            txtProductName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtProductName.Margin = new Padding(0, 3, 14, 5);
            txtProductName.PlaceholderText = "Nhập tên sản phẩm...";
            tlpProductInfo.Controls.Add(txtProductName, 3, 0);

            lblCategory.Anchor = AnchorStyles.Left;
            lblCategory.AutoSize = true;
            lblCategory.Margin = new Padding(0, 5, 8, 5);
            lblCategory.Text = "Danh mục:";
            tlpProductInfo.Controls.Add(lblCategory, 4, 0);

            cboCategory.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Margin = new Padding(0, 3, 0, 5);
            tlpProductInfo.Controls.Add(cboCategory, 5, 0);

            lblUnitPrice.Anchor = AnchorStyles.Left;
            lblUnitPrice.AutoSize = true;
            lblUnitPrice.Margin = new Padding(0, 5, 8, 3);
            lblUnitPrice.Text = "Đơn giá (VNĐ):";
            tlpProductInfo.Controls.Add(lblUnitPrice, 0, 1);

            txtUnitPrice.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtUnitPrice.Margin = new Padding(0, 3, 14, 3);
            txtUnitPrice.PlaceholderText = "VD: 15000000";
            tlpProductInfo.Controls.Add(txtUnitPrice, 1, 1);

            lblQuantity.Anchor = AnchorStyles.Left;
            lblQuantity.AutoSize = true;
            lblQuantity.Margin = new Padding(0, 5, 8, 3);
            lblQuantity.Text = "Số lượng:";
            tlpProductInfo.Controls.Add(lblQuantity, 2, 1);

            numQuantity.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            numQuantity.Margin = new Padding(0, 3, 14, 3);
            numQuantity.Maximum = 100000;
            numQuantity.ThousandsSeparator = true;
            tlpProductInfo.Controls.Add(numQuantity, 3, 1);

            grpProductInfo.Controls.Add(tlpProductInfo);
            tlpRoot.Controls.Add(grpProductInfo, 0, 1);

            // grpFunctions
            grpFunctions.AutoSize = true;
            grpFunctions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpFunctions.Dock = DockStyle.Fill;
            grpFunctions.Margin = new Padding(0, 0, 0, 8);
            grpFunctions.Padding = new Padding(10, 6, 10, 8);
            grpFunctions.Text = "Chức năng && Tìm kiếm";

            tlpFunctions.AutoSize = true;
            tlpFunctions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpFunctions.ColumnCount = 8;
            tlpFunctions.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFunctions.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFunctions.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFunctions.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFunctions.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFunctions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFunctions.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFunctions.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFunctions.Dock = DockStyle.Fill;
            tlpFunctions.RowCount = 1;
            tlpFunctions.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            btnAdd.AutoSize = true;
            btnAdd.Margin = new Padding(0, 0, 6, 0);
            btnAdd.MinimumSize = new Size(88, 32);
            btnAdd.Text = "Thêm";
            btnAdd.Click += BtnAdd_Click;
            tlpFunctions.Controls.Add(btnAdd, 0, 0);

            btnUpdate.AutoSize = true;
            btnUpdate.Margin = new Padding(0, 0, 6, 0);
            btnUpdate.MinimumSize = new Size(88, 32);
            btnUpdate.Text = "Sửa";
            btnUpdate.Click += BtnUpdate_Click;
            tlpFunctions.Controls.Add(btnUpdate, 1, 0);

            btnDelete.AutoSize = true;
            btnDelete.Margin = new Padding(0, 0, 6, 0);
            btnDelete.MinimumSize = new Size(88, 32);
            btnDelete.Text = "Xóa";
            btnDelete.Click += BtnDelete_Click;
            tlpFunctions.Controls.Add(btnDelete, 2, 0);

            btnClear.AutoSize = true;
            btnClear.Margin = new Padding(0, 0, 16, 0);
            btnClear.MinimumSize = new Size(92, 32);
            btnClear.Text = "Làm mới";
            btnClear.Click += BtnClear_Click;
            tlpFunctions.Controls.Add(btnClear, 3, 0);

            lblSearch.Anchor = AnchorStyles.Left;
            lblSearch.AutoSize = true;
            lblSearch.Margin = new Padding(0, 6, 8, 4);
            lblSearch.Text = "Tìm Tên SP:";
            tlpFunctions.Controls.Add(lblSearch, 4, 0);

            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.Margin = new Padding(0, 4, 6, 4);
            txtSearch.PlaceholderText = "Nhập từ khóa tên sản phẩm...";
            txtSearch.KeyDown += TxtSearch_KeyDown;
            tlpFunctions.Controls.Add(txtSearch, 5, 0);

            btnSearch.AutoSize = true;
            btnSearch.Margin = new Padding(0, 0, 6, 0);
            btnSearch.MinimumSize = new Size(92, 32);
            btnSearch.Text = "Tìm kiếm";
            btnSearch.Click += BtnSearch_Click;
            tlpFunctions.Controls.Add(btnSearch, 6, 0);

            btnShowAll.AutoSize = true;
            btnShowAll.Margin = new Padding(0);
            btnShowAll.MinimumSize = new Size(96, 32);
            btnShowAll.Text = "Hiện tất cả";
            btnShowAll.Click += BtnShowAll_Click;
            tlpFunctions.Controls.Add(btnShowAll, 7, 0);

            grpFunctions.Controls.Add(tlpFunctions);
            tlpRoot.Controls.Add(grpFunctions, 0, 2);

            // grpGrid
            grpGrid.Dock = DockStyle.Fill;
            grpGrid.Padding = new Padding(8);
            grpGrid.Text = "Danh sách sản phẩm (BindingSource -> List<Product>)";

            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.SelectionChanged += DgvProducts_SelectionChanged;
            dgvProducts.CellClick += DgvProducts_CellClick;
            grpGrid.Controls.Add(dgvProducts);

            tlpRoot.Controls.Add(grpGrid, 0, 3);

            // statusStrip
            statusStrip.Font = new Font("Segoe UI", 9F);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblTotal, lblInfo });
            lblTotal.BorderSides = ToolStripStatusLabelBorderSides.Right;
            lblTotal.Text = "Tổng số sản phẩm: 0";
            lblInfo.Spring = true;
            lblInfo.TextAlign = ContentAlignment.MiddleRight;
            lblInfo.Text = "Bài 5.3 - Đỗ Việt Hoàng (24810310199)";

            // frmProductManager
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1060, 640);
            Controls.Add(tlpRoot);
            Controls.Add(statusStrip);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(880, 520);
            Name = "frmProductManager";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài 5.3: Quản lý Danh sách Sản phẩm trong Bộ nhớ - Đỗ Việt Hoàng (24810310199)";
            Load += FrmProductManager_Load;

            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            grpProductInfo.ResumeLayout(false);
            grpProductInfo.PerformLayout();
            tlpProductInfo.ResumeLayout(false);
            tlpProductInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            grpFunctions.ResumeLayout(false);
            grpFunctions.PerformLayout();
            tlpFunctions.ResumeLayout(false);
            tlpFunctions.PerformLayout();
            grpGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
