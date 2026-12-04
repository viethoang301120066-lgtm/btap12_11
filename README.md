# BÀI TẬP LẬP TRÌNH .NET WINFORMS — CHƯƠNG 5 (BÀI 5.1 – BÀI 5.4)

## Thông tin sinh viên
- **Họ và tên:** Đỗ Việt Hoàng
- **Mã sinh viên (MSV):** `24810310199`
- **Môn học:** Lập trình .NET (Windows Forms — Kiến trúc 3-Tier)

---

## Danh sách 4 bài tập

| STT | Thư mục | Tên bài tập | Trọng tâm Controls & Kỹ thuật | Tài liệu chi tiết |
| :-: | :--- | :--- | :--- | :--- |
| **5.1** | `Bai5_1_DangKyTaiKhoan/` | **Bài 5.1:** Form Đăng ký Tài khoản & Bắt lỗi Giao diện | `TextBox` (`UseSystemPasswordChar`), `DateTimePicker`, `RadioButton`, `CheckBox`, `ErrorProvider` (`epCheck`) kiểm tra tuổi >= 18 & khớp mật khẩu | [Xem README Bài 5.1](Bai5_1_DangKyTaiKhoan/README.md) |
| **5.2** | `Bai5_2_TinhTienDichVu/` | **Bài 5.2:** Bảng Tính tiền Dịch vụ & Chiết khấu Đơn hàng | `ComboBox` (`cboCategory`), `ListBox` (`lstAvailableServices`, `lstSelectedServices`), nút `>` / `<` / `<<`, Double-Click, mã giảm giá & chiết khấu tự động | [Xem README Bài 5.2](Bai5_2_TinhTienDichVu/README.md) |
| **5.3** | `Bai5_3_QuanLySanPham/` | **Bài 5.3:** Form Quản lý Danh sách Sản phẩm trong Bộ nhớ | Lớp `Product`, `List<Product>` + `BindingSource`, `DataGridView` (`dgvProducts`), Thêm/Sửa/Xóa (xác nhận `MessageBox`), Tìm kiếm theo Tên SP | [Xem README Bài 5.3](Bai5_3_QuanLySanPham/README.md) |
| **5.4** | `Bai5_4_QuanLyNhanSu_TreeListView/` | **Bài 5.4:** Trình Quản lý Tổ chức & Nhân sự Chuyên nghiệp | `SplitContainer`, `TreeView` (`tvDepartments` 3 cấp Công ty → Phòng ban → Nhóm), `ListView` (`lsvEmployees`), `ImageList`, chuyển đổi chế độ xem (`Details`, `LargeIcon`, `SmallIcon`, `Tile`, `List`) | [Xem README Bài 5.4](Bai5_4_QuanLyNhanSu_TreeListView/README.md) |

---

## Cấu trúc chuẩn 3-Tier

```text
btap12_11/
├── README.md
├── .gitignore
├── Bai5_1_DangKyTaiKhoan/              # Solution 3-Tier + 3 ảnh minh họa
├── Bai5_2_TinhTienDichVu/              # Solution 3-Tier + 3 ảnh minh họa
├── Bai5_3_QuanLySanPham/               # Solution 3-Tier + 3 ảnh minh họa
└── Bai5_4_QuanLyNhanSu_TreeListView/   # Solution 3-Tier + 3 ảnh minh họa
```

---

## Yêu cầu môi trường & Hướng dẫn chạy nhanh

- **SDK:** .NET 8.0 SDK (`net8.0-windows`)
- **IDE:** Visual Studio 2022 (hoặc .NET CLI)

```powershell
# Chạy Bài 5.1 - Form Đăng ký Tài khoản
dotnet run --project Bai5_1_DangKyTaiKhoan/GUI/AccountRegister.GUI.csproj

# Chạy Bài 5.2 - Bảng Tính tiền Dịch vụ & Chiết khấu
dotnet run --project Bai5_2_TinhTienDichVu/GUI/ServiceBilling.GUI.csproj

# Chạy Bài 5.3 - Quản lý Danh sách Sản phẩm (DataGridView)
dotnet run --project Bai5_3_QuanLySanPham/GUI/ProductMemory.GUI.csproj

# Chạy Bài 5.4 - Trình Quản lý Tổ chức & Nhân sự (TreeView & ListView)
dotnet run --project Bai5_4_QuanLyNhanSu_TreeListView/GUI/OrgExplorer.GUI.csproj
```
