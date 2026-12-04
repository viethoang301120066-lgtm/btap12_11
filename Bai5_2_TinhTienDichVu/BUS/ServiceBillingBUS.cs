using ServiceBilling.DAL;
using ServiceBilling.DTO;

namespace ServiceBilling.BUS
{
    public class ServiceBillingBUS
    {
        private readonly ServiceDAL _dal = new();

        public List<string> GetCategories() => _dal.GetCategories();

        public List<ServiceItemDTO> GetServicesByCategory(string category) => _dal.GetServicesByCategory(category);

        public (bool Valid, decimal DiscountPercent, string Message) ApplyVoucherCode(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                return (false, 0m, "Nhập mã: VIP10, SV15, VIP20");
            }

            if (_dal.TryResolveVoucher(code, out decimal percent))
            {
                return (true, percent, $"Đã áp mã {code.Trim().ToUpperInvariant()} (-{percent:0}%)");
            }

            return (false, 0m, $"Mã '{code.Trim()}' không hợp lệ");
        }

        public BillingSummaryDTO CalculateBill(IEnumerable<ServiceItemDTO> selectedServices, decimal discountPercent)
        {
            decimal subTotal = selectedServices.Sum(s => s.UnitPrice);
            decimal clampedDiscount = Math.Clamp(discountPercent, 0m, 100m);
            decimal discountAmount = Math.Round(subTotal * clampedDiscount / 100m, 0);
            decimal finalTotal = subTotal - discountAmount;

            return new BillingSummaryDTO
            {
                SubTotal = subTotal,
                DiscountPercent = clampedDiscount,
                DiscountAmount = discountAmount,
                FinalTotal = finalTotal
            };
        }
    }
}
