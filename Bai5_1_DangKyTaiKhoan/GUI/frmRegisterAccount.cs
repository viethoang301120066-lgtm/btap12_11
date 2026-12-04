using AccountRegister.BUS;
using AccountRegister.DTO;

namespace AccountRegister.GUI
{
    public partial class frmRegisterAccount : Form
    {
        private readonly AccountBUS _accountBus = new();

        public frmRegisterAccount()
        {
            InitializeComponent();
        }

        private string GetSelectedGender()
        {
            if (rdoFemale.Checked) return "Nữ";
            if (rdoOther.Checked) return "Khác";
            return "Nam";
        }

        private bool ValidateRegistrationForm()
        {
            epCheck.Clear();
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                epCheck.SetError(txtUsername, "Tên đăng nhập không được để trống!");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                epCheck.SetError(txtPassword, "Mật khẩu không được để trống!");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtConfirmPassword.Text) || txtConfirmPassword.Text != txtPassword.Text)
            {
                epCheck.SetError(txtConfirmPassword, "Mật khẩu xác nhận không khớp với mật khẩu ban đầu!");
                isValid = false;
            }

            int age = AccountBUS.CalculateAge(dtpBirthDate.Value, DateTime.Today);
            if (age < 18)
            {
                epCheck.SetError(dtpBirthDate, $"Độ tuổi hiện tại ({age} tuổi) phải từ đủ 18 tuổi trở lên!");
                isValid = false;
            }

            if (!chkTerms.Checked)
            {
                epCheck.SetError(chkTerms, "Bạn phải tích chọn đồng ý với Điều khoản dịch vụ!");
                isValid = false;
            }

            return isValid;
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            if (!ValidateRegistrationForm())
            {
                return;
            }

            var account = new AccountDTO
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text,
                BirthDate = dtpBirthDate.Value.Date,
                Gender = GetSelectedGender(),
                AcceptedTerms = chkTerms.Checked
            };

            var result = _accountBus.Register(account);
            if (!result.Success)
            {
                epCheck.SetError(txtUsername, result.Message);
                MessageBox.Show(result.Message, "Lỗi đăng ký", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int age = AccountBUS.CalculateAge(account.BirthDate, DateTime.Today);
            MessageBox.Show(
                $"{result.Message}\n\n" +
                $"- Tên đăng nhập: {account.Username}\n" +
                $"- Ngày sinh: {account.BirthDate:dd/MM/yyyy} ({age} tuổi)\n" +
                $"- Giới tính: {account.Gender}",
                "Đăng ký thành công",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void BtnReset_Click(object? sender, EventArgs e)
        {
            epCheck.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            dtpBirthDate.Value = new DateTime(2004, 10, 15);
            rdoMale.Checked = true;
            chkTerms.Checked = false;
            txtUsername.Focus();
        }
    }
}
