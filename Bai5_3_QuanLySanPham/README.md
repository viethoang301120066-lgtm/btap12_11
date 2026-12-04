# BÀI 5.3: FORM QUẢN LÝ DANH SÁCH SẢN PHẨM TRONG BỘ NHỚ (DATAGRIDVIEW CƠ BẢN)

## Thông tin sinh viên
- **Họ và tên:** Đỗ Việt Hoàng
- **Mã sinh viên (MSV):** `24810310199`
- **Chủ đề:** Lớp đối tượng `Product`, sử dụng `List<Product>` qua `BindingSource` hiển thị lên `DataGridView` (`dgvProducts`), CRUD & Tìm kiếm theo Tên SP

---

## 1. Cấu trúc Solution 3-Tier

```text
Bai5_3_QuanLySanPham/
├── Bai5_3_QuanLySanPham.sln
├── Database/ScriptDB.sql          # Script tạo CSDL InMemoryProductDB & dữ liệu mẫu
├── DTO/Product.cs                 # Lớp Product (ProductId, ProductName, UnitPrice, Quantity, Category)
├── DAL/ProductDAL.cs              # Quản lý List<Product> trong bộ nhớ
├── BUS/ProductBUS.cs              # Validation, Thêm/Sửa/Xóa & Tìm kiếm theo Tên SP
├── GUI/frmProductManager.cs       # BindingSource -> dgvProducts, đổ ngược dòng chọn, xác nhận xóa
├── Images/                        # 3 ảnh chụp màn hình chức năng
└── README.md
```

---

## 2. Chức năng đã triển khai
- Định nghĩa lớp `Product` với đầy đủ 5 thuộc tính: `ProductId`, `ProductName`, `UnitPrice`, `Quantity`, `Category`.
- Ràng buộc `List<Product>` thông qua `BindingSource` lên `dgvProducts` (`AutoGenerateColumns = false`, `FullRowSelect`, `ReadOnly = true`, định dạng tiền tệ `#,##0 VNĐ`).
- Click chọn 1 dòng trên `dgvProducts` tự động đẩy ngược dữ liệu lên các ô nhập liệu trong `GroupBox Thông tin sản phẩm`.
- Đầy đủ chức năng **Thêm**, **Sửa**, **Xóa** (có hộp thoại xác nhận `MessageBox` Yes/No trước khi xóa) và **Tìm kiếm theo Tên SP**.

---

## 3. Ảnh chụp màn hình chức năng

1. **Giao diện chính hiển thị `List<Product>` qua `BindingSource` lên `dgvProducts`:**

   ![Giao diện chính Bài 5.3](Images/01_products_main.png)

2. **Thêm mới sản phẩm `SP06` và Tìm kiếm theo từ khóa `"Laptop"`:**

   ![Thêm và tìm kiếm sản phẩm](Images/02_products_add_search.png)

3. **Hộp thoại xác nhận Xóa sản phẩm (`MessageBox` Yes/No — Icon `Question`):**

   ![Xác nhận xóa sản phẩm](Images/03_products_delete_confirm.png)
