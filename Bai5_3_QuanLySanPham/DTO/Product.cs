namespace ProductMemory.DTO
{
    /// <summary>
    /// Lớp đối tượng Product với 5 thuộc tính chuẩn theo yêu cầu Bài 5.3.
    /// </summary>
    public class Product
    {
        public string ProductId { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public string Category { get; set; } = string.Empty;
    }
}
