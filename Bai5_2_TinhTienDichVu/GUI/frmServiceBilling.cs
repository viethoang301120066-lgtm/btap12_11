using System.Globalization;
using ServiceBilling.BUS;
using ServiceBilling.DTO;

namespace ServiceBilling.GUI
{
    public partial class frmServiceBilling : Form
    {
        private readonly ServiceBillingBUS _bus = new();

        public frmServiceBilling()
        {
            InitializeComponent();
        }

        private void FrmServiceBilling_Load(object? sender, EventArgs e)
        {
            cboCategory.DataSource = _bus.GetCategories();
            if (cboCategory.Items.Count > 0)
            {
                cboCategory.SelectedIndex = 0;
            }
            RecalculateTotals();
        }

        private void CboCategory_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboCategory.SelectedItem is not string category)
            {
                return;
            }

            lstAvailableServices.Items.Clear();
            foreach (var service in _bus.GetServicesByCategory(category))
            {
                lstAvailableServices.Items.Add(service);
            }

            if (lstAvailableServices.Items.Count > 0)
            {
                lstAvailableServices.SelectedIndex = 0;
            }
        }

        private void AddSelectedAvailableService()
        {
            if (lstAvailableServices.SelectedItem is not ServiceItemDTO service)
            {
                return;
            }

            lstSelectedServices.Items.Add(service);
            lstSelectedServices.SelectedIndex = lstSelectedServices.Items.Count - 1;
            RecalculateTotals();
        }

        private void BtnSelect_Click(object? sender, EventArgs e)
        {
            AddSelectedAvailableService();
        }

        private void LstAvailableServices_DoubleClick(object? sender, EventArgs e)
        {
            AddSelectedAvailableService();
        }

        private void BtnRemove_Click(object? sender, EventArgs e)
        {
            int idx = lstSelectedServices.SelectedIndex;
            if (idx < 0)
            {
                return;
            }

            lstSelectedServices.Items.RemoveAt(idx);
            if (lstSelectedServices.Items.Count > 0)
            {
                lstSelectedServices.SelectedIndex = Math.Min(idx, lstSelectedServices.Items.Count - 1);
            }
            RecalculateTotals();
        }

        private void BtnClearAll_Click(object? sender, EventArgs e)
        {
            lstSelectedServices.Items.Clear();
            RecalculateTotals();
        }

        private void BtnApplyVoucher_Click(object? sender, EventArgs e)
        {
            var result = _bus.ApplyVoucherCode(txtVoucherCode.Text);
            lblVoucherStatus.Text = result.Message;
            if (result.Valid)
            {
                numDiscountPercent.Value = result.DiscountPercent;
            }
            RecalculateTotals();
        }

        private void NumDiscountPercent_ValueChanged(object? sender, EventArgs e)
        {
            RecalculateTotals();
        }

        private void RecalculateTotals()
        {
            var selected = lstSelectedServices.Items.OfType<ServiceItemDTO>().ToList();
            grpSelected.Text = $"Dịch vụ đã chọn thanh toán ({selected.Count} dịch vụ)";

            var summary = _bus.CalculateBill(selected, numDiscountPercent.Value);
            lblSubTotal.Text = $"{summary.SubTotal.ToString("#,##0", CultureInfo.InvariantCulture)} VNĐ";
            lblDiscountAmount.Text = $"-{summary.DiscountAmount.ToString("#,##0", CultureInfo.InvariantCulture)} VNĐ ({summary.DiscountPercent:0}%)";
            lblFinalTotal.Text = $"{summary.FinalTotal.ToString("#,##0", CultureInfo.InvariantCulture)} VNĐ";
        }
    }
}
