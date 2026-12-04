using System.Globalization;

namespace ServiceBilling.DTO
{
    public class ServiceItemDTO
    {
        public string ServiceId { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }

        public override string ToString()
        {
            string priceStr = UnitPrice.ToString("#,##0", CultureInfo.InvariantCulture);
            return $"{ServiceName} — {priceStr} VNĐ";
        }
    }

    public class BillingSummaryDTO
    {
        public decimal SubTotal { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal FinalTotal { get; set; }
    }
}
