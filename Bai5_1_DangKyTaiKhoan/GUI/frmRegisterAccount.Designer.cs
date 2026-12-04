namespace AccountRegister.GUI
{
    partial class frmRegisterAccount
    {
        private System.ComponentModel.IContainer components = null!;

        private TableLayoutPanel tlpRoot = null!;
        private TableLayoutPanel tlpHeader = null!;
        private Label lblTitle = null!;
        private Label lblStudent = null!;

        private GroupBox grpPersonal = null!;
        private TableLayoutPanel tlpPersonal = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
        private Label lblConfirmPassword = null!;
        private TextBox txtConfirmPassword = null!;

        private GroupBox grpAdditional = null!;
        private TableLayoutPanel tlpAdditional = null!;
        private Label lblBirthDate = null!;
        private DateTimePicker dtpBirthDate = null!;
        private Label lblGender = null!;
        private FlowLayoutPanel flpGender = null!;
        private RadioButton rdoMale = null!;
        private RadioButton rdoFemale = null!;
        private RadioButton rdoOther = null!;
        private CheckBox chkTerms = null!;

        private FlowLayoutPanel flpActions = null!;
        private Button btnRegister = null!;
        private Button btnReset = null!;

        private ErrorProvider epCheck = null!;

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

            grpPersonal = new GroupBox();
            tlpPersonal = new TableLayoutPanel();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();

            grpAdditional = new GroupBox();
            tlpAdditional = new TableLayoutPanel();
            lblBirthDate = new Label();
            dtpBirthDate = new DateTimePicker();
            lblGender = new Label();
            flpGender = new FlowLayoutPanel();
            rdoMale = new RadioButton();
            rdoFemale = new RadioButton();
            rdoOther = new RadioButton();
            chkTerms = new CheckBox();

            flpActions = new FlowLayoutPanel();
            btnRegister = new Button();
            btnReset = new Button();

            epCheck = new ErrorProvider(components);

            tlpRoot.SuspendLayout();
            tlpHeader.SuspendLayout();
            grpPersonal.SuspendLayout();
            tlpPersonal.SuspendLayout();
            grpAdditional.SuspendLayout();
            tlpAdditional.SuspendLayout();
            flpGender.SuspendLayout();
            flpActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)epCheck).BeginInit();
            SuspendLayout();

            epCheck.ContainerControl = this;
            epCheck.BlinkStyle = ErrorBlinkStyle.AlwaysBlink;

            // tlpRoot
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Padding = new Padding(16, 12, 16, 14);
            tlpRoot.RowCount = 4;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // tlpHeader
            tlpHeader.AutoSize = true;
            tlpHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpHeader.ColumnCount = 1;
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.Dock = DockStyle.Fill;
            tlpHeader.Margin = new Padding(0, 0, 0, 10);
            tlpHeader.RowCount = 2;
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblTitle.Text = "ĐĂNG KÝ TÀI KHOẢN NGƯỜI DÙNG (ERRORPROVIDER)";
            lblTitle.UseMnemonic = false;
            tlpHeader.Controls.Add(lblTitle, 0, 0);

            lblStudent.AutoSize = true;
            lblStudent.Font = new Font("Segoe UI", 9F);
            lblStudent.Text = "Sinh viên: Đỗ Việt Hoàng - MSV: 24810310199 | Bài 5.1";
            tlpHeader.Controls.Add(lblStudent, 0, 1);

            tlpRoot.Controls.Add(tlpHeader, 0, 0);

            // grpPersonal
            grpPersonal.AutoSize = true;
            grpPersonal.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpPersonal.Dock = DockStyle.Fill;
            grpPersonal.Margin = new Padding(0, 0, 0, 10);
            grpPersonal.Padding = new Padding(12, 8, 12, 10);
            grpPersonal.Text = "Thông tin cá nhân";

            tlpPersonal.AutoSize = true;
            tlpPersonal.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpPersonal.ColumnCount = 2;
            tlpPersonal.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
            tlpPersonal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPersonal.Dock = DockStyle.Fill;
            tlpPersonal.RowCount = 3;
            for (int i = 0; i < 3; i++) tlpPersonal.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblUsername.Anchor = AnchorStyles.Left;
            lblUsername.AutoSize = true;
            lblUsername.Margin = new Padding(0, 6, 8, 6);
            lblUsername.Text = "Tên đăng nhập:";
            tlpPersonal.Controls.Add(lblUsername, 0, 0);

            txtUsername.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtUsername.Margin = new Padding(0, 4, 28, 6);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Nhập tên đăng nhập...";
            tlpPersonal.Controls.Add(txtUsername, 1, 0);

            lblPassword.Anchor = AnchorStyles.Left;
            lblPassword.AutoSize = true;
            lblPassword.Margin = new Padding(0, 6, 8, 6);
            lblPassword.Text = "Mật khẩu:";
            tlpPersonal.Controls.Add(lblPassword, 0, 1);

            txtPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtPassword.Margin = new Padding(0, 4, 28, 6);
            txtPassword.Name = "txtPassword";
            txtPassword.UseSystemPasswordChar = true;
            tlpPersonal.Controls.Add(txtPassword, 1, 1);

            lblConfirmPassword.Anchor = AnchorStyles.Left;
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Margin = new Padding(0, 6, 8, 6);
            lblConfirmPassword.Text = "Xác nhận mật khẩu:";
            tlpPersonal.Controls.Add(lblConfirmPassword, 0, 2);

            txtConfirmPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtConfirmPassword.Margin = new Padding(0, 4, 28, 4);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.UseSystemPasswordChar = true;
            tlpPersonal.Controls.Add(txtConfirmPassword, 1, 2);

            grpPersonal.Controls.Add(tlpPersonal);
            tlpRoot.Controls.Add(grpPersonal, 0, 1);

            // grpAdditional
            grpAdditional.AutoSize = true;
            grpAdditional.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpAdditional.Dock = DockStyle.Fill;
            grpAdditional.Margin = new Padding(0, 0, 0, 12);
            grpAdditional.Padding = new Padding(12, 8, 12, 10);
            grpAdditional.Text = "Thông tin bổ sung";

            tlpAdditional.AutoSize = true;
            tlpAdditional.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpAdditional.ColumnCount = 2;
            tlpAdditional.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 165F));
            tlpAdditional.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpAdditional.Dock = DockStyle.Fill;
            tlpAdditional.RowCount = 3;
            for (int i = 0; i < 3; i++) tlpAdditional.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblBirthDate.Anchor = AnchorStyles.Left;
            lblBirthDate.AutoSize = true;
            lblBirthDate.Margin = new Padding(0, 6, 8, 6);
            lblBirthDate.Text = "Ngày sinh (>= 18 tuổi):";
            tlpAdditional.Controls.Add(lblBirthDate, 0, 0);

            dtpBirthDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpBirthDate.CustomFormat = "dd/MM/yyyy";
            dtpBirthDate.Format = DateTimePickerFormat.Custom;
            dtpBirthDate.Margin = new Padding(0, 4, 28, 6);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Value = new DateTime(2004, 10, 15);
            tlpAdditional.Controls.Add(dtpBirthDate, 1, 0);

            lblGender.Anchor = AnchorStyles.Left;
            lblGender.AutoSize = true;
            lblGender.Margin = new Padding(0, 6, 8, 6);
            lblGender.Text = "Giới tính:";
            tlpAdditional.Controls.Add(lblGender, 0, 1);

            flpGender.AutoSize = true;
            flpGender.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpGender.Margin = new Padding(0, 4, 0, 6);

            rdoMale.AutoSize = true;
            rdoMale.Checked = true;
            rdoMale.Margin = new Padding(0, 2, 18, 2);
            rdoMale.Text = "Nam";
            flpGender.Controls.Add(rdoMale);

            rdoFemale.AutoSize = true;
            rdoFemale.Margin = new Padding(0, 2, 18, 2);
            rdoFemale.Text = "Nữ";
            flpGender.Controls.Add(rdoFemale);

            rdoOther.AutoSize = true;
            rdoOther.Margin = new Padding(0, 2, 0, 2);
            rdoOther.Text = "Khác";
            flpGender.Controls.Add(rdoOther);

            tlpAdditional.Controls.Add(flpGender, 1, 1);

            chkTerms.AutoSize = true;
            chkTerms.Margin = new Padding(0, 6, 28, 4);
            chkTerms.Name = "chkTerms";
            chkTerms.Text = "Tôi đã đọc và đồng ý với Điều khoản dịch vụ";
            tlpAdditional.Controls.Add(chkTerms, 1, 2);

            grpAdditional.Controls.Add(tlpAdditional);
            tlpRoot.Controls.Add(grpAdditional, 0, 2);

            // flpActions
            flpActions.AutoSize = true;
            flpActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flpActions.Dock = DockStyle.Fill;
            flpActions.FlowDirection = FlowDirection.RightToLeft;

            btnReset.AutoSize = true;
            btnReset.Margin = new Padding(8, 0, 0, 0);
            btnReset.MinimumSize = new Size(120, 36);
            btnReset.Padding = new Padding(12, 4, 12, 4);
            btnReset.Text = "Làm Mới";
            btnReset.Click += BtnReset_Click;
            flpActions.Controls.Add(btnReset);

            btnRegister.AutoSize = true;
            btnRegister.Margin = new Padding(0);
            btnRegister.MinimumSize = new Size(135, 36);
            btnRegister.Padding = new Padding(12, 4, 12, 4);
            btnRegister.Text = "Đăng Ký";
            btnRegister.Click += BtnRegister_Click;
            flpActions.Controls.Add(btnRegister);

            tlpRoot.Controls.Add(flpActions, 0, 3);

            // frmRegisterAccount
            AcceptButton = btnRegister;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(660, 480);
            Controls.Add(tlpRoot);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(600, 450);
            Name = "frmRegisterAccount";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bài 5.1: Form Đăng ký Tài khoản (ErrorProvider) - Đỗ Việt Hoàng (24810310199)";

            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            grpPersonal.ResumeLayout(false);
            grpPersonal.PerformLayout();
            tlpPersonal.ResumeLayout(false);
            tlpPersonal.PerformLayout();
            grpAdditional.ResumeLayout(false);
            grpAdditional.PerformLayout();
            tlpAdditional.ResumeLayout(false);
            tlpAdditional.PerformLayout();
            flpGender.ResumeLayout(false);
            flpGender.PerformLayout();
            flpActions.ResumeLayout(false);
            flpActions.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)epCheck).EndInit();
            ResumeLayout(false);
        }
    }
}
