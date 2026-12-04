using ProductMemory.DAL;
using ProductMemory.DTO;

namespace ProductMemory.BUS
{
    public class ProductBUS
    {
        private readonly ProductDAL _dal = new();

        public List<string> GetCategories() => _dal.GetCategories();

        public List<Product> GetProducts(string? searchName = null)
        {
            var list = _dal.GetAll();
            if (string.IsNullOrWhiteSpace(searchName))
            {
                return list;
            }

            string keyword = searchName.Trim();
            return list
                .Where(p => p.ProductName.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public (bool Success, string Message) AddProduct(Product product)
        {
            product.ProductId = product.ProductId.Trim().ToUpperInvariant();
            product.ProductName = product.ProductName.Trim();

            if (string.IsNullOrWhiteSpace(product.ProductId))
                return (false, "Mã SP không được để trống!");
            if (string.IsNullOrWhiteSpace(product.ProductName))
                return (false, "Tên SP không được để trống!");
            if (product.UnitPrice < 0)
                return (false, "Đơn giá không được nhỏ hơn 0!");
            if (product.Quantity < 0)
                return (false, "Số lượng không được nhỏ hơn 0!");

            if (!_dal.Insert(product))
                return (false, $"Mã SP '{product.ProductId}' đã tồn tại trong danh sách.");

            return (true, $"Đã thêm sản phẩm '{product.ProductName}' ({product.ProductId}) thành công.");
        }

        public (bool Success, string Message) UpdateProduct(Product product)
        {
            product.ProductId = product.ProductId.Trim().ToUpperInvariant();
            product.ProductName = product.ProductName.Trim();

            if (string.IsNullOrWhiteSpace(product.ProductId))
                return (false, "Vui lòng chọn sản phẩm cần sửa.");
            if (string.IsNullOrWhiteSpace(product.ProductName))
                return (false, "Tên SP không được để trống!");
            if (product.UnitPrice < 0 || product.Quantity < 0)
                return (false, "Đơn giá và Số lượng không được nhỏ hơn 0!");

            if (!_dal.Update(product))
                return (false, $"Không tìm thấy sản phẩm có mã '{product.ProductId}'.");

            return (true, $"Đã cập nhật sản phẩm '{product.ProductId}'.");
        }

        public (bool Success, string Message) DeleteProduct(string productId)
        {
            if (!_dal.Delete(productId.Trim()))
                return (false, $"Không tìm thấy sản phẩm '{productId}'.");

            return (true, $"Đã xóa sản phẩm '{productId}'.");
        }
    }
}
