namespace ServiceBilling.GUI
{
    partial class frmServiceBilling
    {
        private System.ComponentModel.IContainer components = null!;

        private TableLayoutPanel tlpRoot = null!;
        private TableLayoutPanel tlpHeader = null!;
        private Label lblTitle = null!;
        private Label lblStudent = null!;

        private TableLayoutPanel tlpCategoryBar = null!;
        private Label lblCategory = null!;
        private ComboBox cboCategory = null!;
        private Label lblHint = null!;

        private TableLayoutPanel tlpLists = null!;
        private GroupBox grpAvailable = null!;
        private ListBox lstAvailableServices = null!;

        private TableLayoutPanel tlpTransferButtons = null!;
        private Button btnSelect = null!;
        private Button btnRemove = null!;
        private Button btnClearAll = null!;

        private GroupBox grpSelected = null!;
        private ListBox lstSelectedServices = null!;

        private GroupBox grpBilling = null!;
        private TableLayoutPanel tlpBilling = null!;
        private Label lblSubTotalCaption = null!;
        private Label lblSubTotal = null!;
        private Label lblVoucherCaption = null!;
        private FlowLayoutPanel flpVoucher = null!;
        private TextBox txtVoucherCode = null!;
        private Button btnApplyVoucher = null!;
        private Label lblVoucherStatus = null!;
        private Label lblDiscountPercentCaption = null!;
        private NumericUpDown numDiscountPercent = null!;
        private Label lblDiscountAmountCaption = null!;
        private Label lblDiscountAmount = null!;
        private Label lblFinalTotalCaption = null!;
        private Label lblFinalTotal = null!;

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

            tlpCategoryBar = new TableLayoutPanel();
            lblCategory = new Label();
            cboCategory = new ComboBox();
            lblHint = new Label();

            tlpLists = new TableLayoutPanel();
            grpAvailable = new GroupBox();
            lstAvailableServices = new ListBox();
            tlpTransferButtons = new TableLayoutPanel();
            btnSelect = new Button();
            btnRemove = new Button();
            btnClearAll = new Button();
            grpSelected = new GroupBox();
            lstSelectedServices = new ListBox();

            grpBilling = new GroupBox();
            tlpBilling = new TableLayoutPanel();
            lblSubTotalCaption = new Label();
            lblSubTotal = new Label();
            lblVoucherCaption = new Label();
            flpVoucher = new FlowLayoutPanel();
            txtVoucherCode = new TextBox();
            btnApplyVoucher = new Button();
            lblVoucherStatus = new Label();
            lblDiscountPercentCaption = new Label();
            numDiscountPercent = new NumericUpDown();
            lblDiscountAmountCaption = new Label();
            lblDiscountAmount = new Label();
            lblFinalTotalCaption = new Label();
            lblFinalTotal = new Label();

            tlpRoot.SuspendLayout();
            tlpHeader.SuspendLayout();
            tlpCategoryBar.SuspendLayout();
            tlpLists.SuspendLayout();
            grpAvailable.SuspendLayout();
            tlpTransferButtons.SuspendLayout();
            grpSelected.SuspendLayout();
            grpBilling.SuspendLayout();
            tlpBilling.SuspendLayout();
            flpVoucher.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDiscountPercent).BeginInit();
            SuspendLayout();

            // tlpRoot
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Padding = new Padding(12, 10, 12, 12);
            tlpRoot.RowCount = 4;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));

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
            lblTitle.Text = "BẢNG TÍNH TIỀN DỊCH VỤ & CHIẾT KHẤU ĐƠN HÀNG (LISTBOX & COMBOBOX)";
            lblTitle.UseMnemonic = false;
            tlpHeader.Controls.Add(lblTitle, 0, 0);

            lblStudent.AutoSize = true;
            lblStudent.Font = new Font("Segoe UI", 9F);
            lblStudent.Text = "Sinh viên: Đỗ Việt Hoàng - MSV: 24810310199 | Bài 5.2";
            tlpHeader.Controls.Add(lblStudent, 0, 1);

            tlpRoot.Controls.Add(tlpHeader, 0, 0);

            // tlpCategoryBar
            tlpCategoryBar.AutoSize = true;
            tlpCategoryBar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpCategoryBar.ColumnCount = 3;
            tlpCategoryBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpCategoryBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260F));
            tlpCategoryBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCategoryBar.Dock = DockStyle.Fill;
            tlpCategoryBar.Margin = new Padding(0, 0, 0, 8);
            tlpCategoryBar.RowCount = 1;
            tlpCategoryBar.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblCategory.Anchor = AnchorStyles.Left;
            lblCategory.AutoSize = true;
            lblCategory.Margin = new Padding(0, 4, 10, 4);
            lblCategory.Text = "Loại dịch vụ:";
            tlpCategoryBar.Controls.Add(lblCategory, 0, 0);

            cboCategory.Dock = DockStyle.Fill;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Name = "cboCategory";
            cboCategory.SelectedIndexChanged += CboCategory_SelectedIndexChanged;
            tlpCategoryBar.Controls.Add(cboCategory, 1, 0);

            lblHint.Anchor = AnchorStyles.Left;
            lblHint.AutoSize = true;
            lblHint.Margin = new Padding(12, 4, 0, 4);
            lblHint.Text = "(Mẹo: Nhấn nút > hoặc Double Click vào dịch vụ bên trái để thêm vào đơn hàng)";
            tlpCategoryBar.Controls.Add(lblHint, 2, 0);

            tlpRoot.Controls.Add(tlpCategoryBar, 0, 1);

            // tlpLists (45% Left / 90px Buttons / 45% Right)
            tlpLists.ColumnCount = 3;
            tlpLists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpLists.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86F));
            tlpLists.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpLists.Dock = DockStyle.Fill;
            tlpLists.Margin = new Padding(0, 0, 0, 10);
            tlpLists.RowCount = 1;
            tlpLists.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // grpAvailable
            grpAvailable.Dock = DockStyle.Fill;
            grpAvailable.Padding = new Padding(8);
            grpAvailable.Text = "Danh sách dịch vụ hiện có theo loại";

            lstAvailableServices.Dock = DockStyle.Fill;
            lstAvailableServices.IntegralHeight = false;
            lstAvailableServices.Name = "lstAvailableServices";
            lstAvailableServices.DoubleClick += LstAvailableServices_DoubleClick;
            grpAvailable.Controls.Add(lstAvailableServices);
            tlpLists.Controls.Add(grpAvailable, 0, 0);

            // tlpTransferButtons
            tlpTransferButtons.ColumnCount = 1;
            tlpTransferButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTransferButtons.Dock = DockStyle.Fill;
            tlpTransferButtons.Padding = new Padding(6, 0, 6, 0);
            tlpTransferButtons.RowCount = 5;
            tlpTransferButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tlpTransferButtons.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpTransferButtons.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpTransferButtons.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpTransferButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            btnSelect.Dock = DockStyle.Fill;
            btnSelect.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSelect.Height = 36;
            btnSelect.Margin = new Padding(0, 0, 0, 8);
            btnSelect.Name = "btnSelect";
            btnSelect.Text = ">";
            btnSelect.Click += BtnSelect_Click;
            tlpTransferButtons.Controls.Add(btnSelect, 0, 1);

            btnRemove.Dock = DockStyle.Fill;
            btnRemove.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRemove.Height = 36;
            btnRemove.Margin = new Padding(0, 0, 0, 8);
            btnRemove.Name = "btnRemove";
            btnRemove.Text = "<";
            btnRemove.Click += BtnRemove_Click;
            tlpTransferButtons.Controls.Add(btnRemove, 0, 2);

            btnClearAll.Dock = DockStyle.Fill;
            btnClearAll.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClearAll.Height = 36;
            btnClearAll.Margin = new Padding(0);
            btnClearAll.Name = "btnClearAll";
            btnClearAll.Text = "<<";
            btnClearAll.Click += BtnClearAll_Click;
            tlpTransferButtons.Controls.Add(btnClearAll, 0, 3);

            tlpLists.Controls.Add(tlpTransferButtons, 1, 0);

            // grpSelected
            grpSelected.Dock = DockStyle.Fill;
            grpSelected.Padding = new Padding(8);
            grpSelected.Text = "Dịch vụ đã chọn thanh toán (0 dịch vụ)";

            lstSelectedServices.Dock = DockStyle.Fill;
            lstSelectedServices.IntegralHeight = false;
            lstSelectedServices.Name = "lstSelectedServices";
            lstSelectedServices.DoubleClick += BtnRemove_Click;
            grpSelected.Controls.Add(lstSelectedServices);
            tlpLists.Controls.Add(grpSelected, 2, 0);

            tlpRoot.Controls.Add(tlpLists, 0, 2);

            // grpBilling
            grpBilling.AutoSize = true;
            grpBilling.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpBilling.Dock = DockStyle.Fill;
            grpBilling.Padding = new Padding(12, 8, 12, 10);
            grpBilling.Text = "Thông tin tính tiền && Chiết khấu đơn hàng";

            tlpBilling.AutoSize = true;
            tlpBilling.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpBilling.ColumnCount = 4;
            tlpBilling.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpBilling.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpBilling.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpBilling.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            tlpBilling.Dock = DockStyle.Fill;
            tlpBilling.RowCount = 3;
            for (int i = 0; i < 3; i++) tlpBilling.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblSubTotalCaption.Anchor = AnchorStyles.Left;
            lblSubTotalCaption.AutoSize = true;
            lblSubTotalCaption.Margin = new Padding(0, 6, 10, 6);
            lblSubTotalCaption.Text = "Tổng tiền chưa giảm:";
            tlpBilling.Controls.Add(lblSubTotalCaption, 0, 0);

            lblSubTotal.Anchor = AnchorStyles.Left;
            lblSubTotal.AutoSize = true;
            lblSubTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblSubTotal.Margin = new Padding(0, 6, 16, 6);
            lblSubTotal.Text = "0 VNĐ";
            tlpBilling.Controls.Add(lblSubTotal, 1, 0);

            lblVoucherCaption.Anchor = AnchorStyles.Left;
            lblVoucherCaption.AutoSize = true;
            lblVoucherCaption.Margin = new Padding(12, 6, 10, 6);
            lblVoucherCaption.Text = "Mã giảm giá:";
            tlpBilling.Controls.Add(lblVoucherCaption, 2, 0);

            flpVoucher.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            flpVoucher.AutoSize = true;
            flpVoucher.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpVoucher.Margin = new Padding(0, 2, 0, 2);
            flpVoucher.WrapContents = false;

            txtVoucherCode.Margin = new Padding(0, 2, 8, 2);
            txtVoucherCode.PlaceholderText = "VD: SV15";
            txtVoucherCode.Width = 100;
            flpVoucher.Controls.Add(txtVoucherCode);

            btnApplyVoucher.AutoSize = true;
            btnApplyVoucher.Margin = new Padding(0, 0, 8, 0);
            btnApplyVoucher.MinimumSize = new Size(84, 28);
            btnApplyVoucher.Text = "Áp dụng";
            btnApplyVoucher.Click += BtnApplyVoucher_Click;
            flpVoucher.Controls.Add(btnApplyVoucher);

            lblVoucherStatus.Anchor = AnchorStyles.Left;
            lblVoucherStatus.AutoSize = true;
            lblVoucherStatus.Margin = new Padding(0, 5, 0, 0);
            lblVoucherStatus.Text = string.Empty;
            flpVoucher.Controls.Add(lblVoucherStatus);

            tlpBilling.Controls.Add(flpVoucher, 3, 0);

            lblDiscountPercentCaption.Anchor = AnchorStyles.Left;
            lblDiscountPercentCaption.AutoSize = true;
            lblDiscountPercentCaption.Margin = new Padding(0, 6, 10, 6);
            lblDiscountPercentCaption.Text = "Tỷ lệ chiết khấu (%):";
            tlpBilling.Controls.Add(lblDiscountPercentCaption, 0, 1);

            numDiscountPercent.Anchor = AnchorStyles.Left;
            numDiscountPercent.Maximum = 100;
            numDiscountPercent.Minimum = 0;
            numDiscountPercent.Margin = new Padding(0, 4, 16, 4);
            numDiscountPercent.Width = 100;
            numDiscountPercent.ValueChanged += NumDiscountPercent_ValueChanged;
            tlpBilling.Controls.Add(numDiscountPercent, 1, 1);

            lblDiscountAmountCaption.Anchor = AnchorStyles.Left;
            lblDiscountAmountCaption.AutoSize = true;
            lblDiscountAmountCaption.Margin = new Padding(12, 6, 10, 6);
            lblDiscountAmountCaption.Text = "Số tiền chiết khấu:";
            tlpBilling.Controls.Add(lblDiscountAmountCaption, 2, 1);

            lblDiscountAmount.Anchor = AnchorStyles.Left;
            lblDiscountAmount.AutoSize = true;
            lblDiscountAmount.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblDiscountAmount.Margin = new Padding(0, 6, 0, 6);
            lblDiscountAmount.Text = "0 VNĐ";
            tlpBilling.Controls.Add(lblDiscountAmount, 3, 1);

            lblFinalTotalCaption.Anchor = AnchorStyles.Left;
            lblFinalTotalCaption.AutoSize = true;
            lblFinalTotalCaption.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFinalTotalCaption.Margin = new Padding(0, 8, 10, 4);
            lblFinalTotalCaption.Text = "THÀNH TIỀN THANH TOÁN:";
            tlpBilling.Controls.Add(lblFinalTotalCaption, 0, 2);

            lblFinalTotal.Anchor = AnchorStyles.Left;
            lblFinalTotal.AutoSize = true;
            lblFinalTotal.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblFinalTotal.Margin = new Padding(0, 6, 0, 4);
            lblFinalTotal.Text = "0 VNĐ";
            tlpBilling.Controls.Add(lblFinalTotal, 1, 2);
            tlpBilling.SetColumnSpan(lblFinalTotal, 3);

            grpBilling.Controls.Add(tlpBilling);
            tlpRoot.Controls.Add(grpBilling, 0, 3);

            // frmServiceBilling
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 660);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(860, 560);
            Name = "frmServiceBilling";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài 5.2: Bảng Tính tiền Dịch vụ & Chiết khấu Đơn hàng - Đỗ Việt Hoàng (24810310199)";
            Load += FrmServiceBilling_Load;

            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            tlpCategoryBar.ResumeLayout(false);
            tlpCategoryBar.PerformLayout();
            tlpLists.ResumeLayout(false);
            grpAvailable.ResumeLayout(false);
            tlpTransferButtons.ResumeLayout(false);
            grpSelected.ResumeLayout(false);
            grpBilling.ResumeLayout(false);
            grpBilling.PerformLayout();
            tlpBilling.ResumeLayout(false);
            tlpBilling.PerformLayout();
            flpVoucher.ResumeLayout(false);
            flpVoucher.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDiscountPercent).EndInit();
            ResumeLayout(false);
        }
    }
}
