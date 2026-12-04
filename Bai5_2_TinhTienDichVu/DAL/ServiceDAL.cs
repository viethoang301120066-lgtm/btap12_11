using ServiceBilling.DTO;

namespace ServiceBilling.DAL
{
    public class ServiceDAL
    {
        private static readonly List<string> Categories = new()
        {
            "Khám bệnh",
            "Xét nghiệm",
            "Chụp X-Quang",
            "Vắc-xin"
        };

        private static readonly List<ServiceItemDTO> Services = new()
        {
            new ServiceItemDTO { ServiceId = "KB01", CategoryName = "Khám bệnh", ServiceName = "Khám tổng quát nội khoa", UnitPrice = 200_000m },
            new ServiceItemDTO { ServiceId = "KB02", CategoryName = "Khám bệnh", ServiceName = "Khám chuyên khoa Tai - Mũi - Họng", UnitPrice = 250_000m },
            new ServiceItemDTO { ServiceId = "KB03", CategoryName = "Khám bệnh", ServiceName = "Khám tim mạch chuyên sâu", UnitPrice = 350_000m },
            new ServiceItemDTO { ServiceId = "KB04", CategoryName = "Khám bệnh", ServiceName = "Khám răng hàm mặt định kỳ", UnitPrice = 180_000m },

            new ServiceItemDTO { ServiceId = "XN01", CategoryName = "Xét nghiệm", ServiceName = "Xét nghiệm tổng phân tích máu (CBC)", UnitPrice = 150_000m },
            new ServiceItemDTO { ServiceId = "XN02", CategoryName = "Xét nghiệm", ServiceName = "Xét nghiệm sinh hóa gan - thận", UnitPrice = 420_000m },
            new ServiceItemDTO { ServiceId = "XN03", CategoryName = "Xét nghiệm", ServiceName = "Xét nghiệm đường huyết & mỡ máu", UnitPrice = 280_000m },

            new ServiceItemDTO { ServiceId = "XQ01", CategoryName = "Chụp X-Quang", ServiceName = "Chụp X-Quang tim phổi thẳng", UnitPrice = 220_000m },
            new ServiceItemDTO { ServiceId = "XQ02", CategoryName = "Chụp X-Quang", ServiceName = "Chụp X-Quang cột sống cổ / thắt lưng", UnitPrice = 320_000m },
            new ServiceItemDTO { ServiceId = "XQ03", CategoryName = "Chụp X-Quang", ServiceName = "Chụp X-Quang khớp gối kỹ thuật số", UnitPrice = 260_000m },

            new ServiceItemDTO { ServiceId = "VX01", CategoryName = "Vắc-xin", ServiceName = "Tiêm vắc-xin Cúm mùa tứ giá", UnitPrice = 350_000m },
            new ServiceItemDTO { ServiceId = "VX02", CategoryName = "Vắc-xin", ServiceName = "Tiêm vắc-xin Viêm gan B (Engerix-B)", UnitPrice = 240_000m },
            new ServiceItemDTO { ServiceId = "VX03", CategoryName = "Vắc-xin", ServiceName = "Tiêm vắc-xin Phế cầu 13 (Prevenar 13)", UnitPrice = 1_290_000m }
        };

        private static readonly Dictionary<string, decimal> VoucherCodes = new(StringComparer.OrdinalIgnoreCase)
        {
            ["VIP10"] = 10m,
            ["SV15"] = 15m,
            ["VIP20"] = 20m
        };

        public List<string> GetCategories() => Categories.ToList();

        public List<ServiceItemDTO> GetServicesByCategory(string categoryName)
        {
            return Services
                .Where(s => string.Equals(s.CategoryName, categoryName, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public bool TryResolveVoucher(string code, out decimal discountPercent)
        {
            return VoucherCodes.TryGetValue(code.Trim(), out discountPercent);
        }
    }
}
