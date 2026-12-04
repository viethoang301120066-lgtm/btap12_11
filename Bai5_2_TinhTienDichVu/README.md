# BÀI 5.2: BẢNG TÍNH TIỀN DỊCH VỤ VÀ CHIẾT KHẤU ĐƠN HÀNG (LISTBOX & COMBOBOX)

## Thông tin sinh viên
- **Họ và tên:** Đỗ Việt Hoàng
- **Mã sinh viên (MSV):** `24810310199`
- **Chủ đề:** Quản lý danh sách động với `ComboBox` & `ListBox`, chuyển phần tử bằng nút `>` / `<` / `<<` hoặc Double-Click, tính tổng tiền & áp dụng mã giảm giá / chiết khấu

---

## 1. Cấu trúc Solution 3-Tier

```text
Bai5_2_TinhTienDichVu/
├── Bai5_2_TinhTienDichVu.sln
├── Database/ScriptDB.sql            # Script tạo CSDL MedicalServiceBillingDB & danh mục dịch vụ
├── DTO/ServiceBillingModels.cs      # ServiceItemDTO, BillingSummaryDTO
├── DAL/ServiceDAL.cs                # Danh mục 4 loại dịch vụ & mã giảm giá (VIP10, SV15, VIP20)
├── BUS/ServiceBillingBUS.cs         # Nghiệp vụ áp mã giảm giá & tính tổng/chiết khấu/thành tiền
├── GUI/frmServiceBilling.cs         # ComboBox, 2 ListBox, nút >, <, <<, Double-Click & tự tính tiền
├── Images/                          # 3 ảnh chụp màn hình chức năng
└── README.md
```

---

## 2. Chức năng đã triển khai
- `cboCategory`: Chọn 4 nhóm dịch vụ (`Khám bệnh`, `Xét nghiệm`, `Chụp X-Quang`, `Vắc-xin`), tự động nạp danh sách dịch vụ tương ứng vào `lstAvailableServices`.
- Chuyển dịch vụ sang `lstSelectedServices` bằng nút **`>`** hoặc **Double-Click** vào mục dịch vụ; bỏ bớt bằng **`<`** hoặc xóa toàn bộ bằng **`<<`**.
- Tự động tính lại **Tổng tiền chưa giảm**, **Số tiền chiết khấu** (qua `NumericUpDown` hoặc nhập mã giảm giá `VIP10` / `SV15` / `VIP20`), và **Thành tiền thanh toán** ngay khi danh sách thay đổi.

---

## 3. Ảnh chụp màn hình chức năng

1. **Chọn loại dịch vụ trên `cboCategory` nạp danh sách vào `lstAvailableServices`:**

   ![Giao diện chính Bài 5.2](Images/01_billing_category_services.png)

2. **Chọn nhiều dịch vụ sang `lstSelectedServices` & áp dụng mã giảm giá `SV15` (15%):**

   ![Chọn dịch vụ và áp chiết khấu](Images/02_billing_selected_discount.png)

3. **Bỏ bớt dịch vụ bằng nút `<` — hệ thống tự động tính lại toàn bộ hóa đơn:**

   ![Bỏ dịch vụ và tự tính lại](Images/03_billing_remove_and_recalc.png)
