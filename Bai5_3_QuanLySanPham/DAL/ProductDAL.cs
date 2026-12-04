using ProductMemory.DTO;

namespace ProductMemory.DAL
{
    public class ProductDAL
    {
        private static readonly List<string> Categories = new()
        {
            "Laptop",
            "Điện thoại",
            "Màn hình",
            "Phụ kiện",
            "Lưu trữ"
        };

        private readonly List<Product> _products = new()
        {
            new Product { ProductId = "SP01", ProductName = "Laptop Lenovo ThinkPad X1 Carbon", UnitPrice = 32_500_000m, Quantity = 8, Category = "Laptop" },
            new Product { ProductId = "SP02", ProductName = "Điện thoại Samsung Galaxy S24", UnitPrice = 19_990_000m, Quantity = 15, Category = "Điện thoại" },
            new Product { ProductId = "SP03", ProductName = "Màn hình Dell UltraSharp U2724D", UnitPrice = 11_490_000m, Quantity = 12, Category = "Màn hình" },
            new Product { ProductId = "SP04", ProductName = "Chuột Logitech G502 X Plus", UnitPrice = 3_190_000m, Quantity = 25, Category = "Phụ kiện" },
            new Product { ProductId = "SP05", ProductName = "Ổ cứng di động WD My Passport 2TB", UnitPrice = 2_150_000m, Quantity = 30, Category = "Lưu trữ" }
        };

        public List<string> GetCategories() => Categories.ToList();

        public List<Product> GetAll() => _products.ToList();

        public bool Exists(string productId) =>
            _products.Any(p => string.Equals(p.ProductId, productId, StringComparison.OrdinalIgnoreCase));

        public bool Insert(Product product)
        {
            if (Exists(product.ProductId)) return false;
            _products.Add(product);
            return true;
        }

        public bool Update(Product product)
        {
            var existing = _products.FirstOrDefault(p =>
                string.Equals(p.ProductId, product.ProductId, StringComparison.OrdinalIgnoreCase));
            if (existing == null) return false;

            existing.ProductName = product.ProductName;
            existing.UnitPrice = product.UnitPrice;
            existing.Quantity = product.Quantity;
            existing.Category = product.Category;
            return true;
        }

        public bool Delete(string productId)
        {
            var existing = _products.FirstOrDefault(p =>
                string.Equals(p.ProductId, productId, StringComparison.OrdinalIgnoreCase));
            if (existing == null) return false;

            _products.Remove(existing);
            return true;
        }
    }
}
