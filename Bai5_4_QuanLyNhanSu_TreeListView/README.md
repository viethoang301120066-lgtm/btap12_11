# BÀI 5.4: TRÌNH QUẢN LÝ PHÒNG BAN & NHÂN SỰ CHUYÊN NGHIỆP (TREEVIEW & LISTVIEW)

## Thông tin sinh viên
- **Họ và tên:** Đỗ Việt Hoàng
- **Mã sinh viên (MSV):** `24810310199`
- **Chủ đề:** Kết hợp `SplitContainer`, `TreeView` (`tvDepartments` phân cấp Công ty → Phòng ban → Nhóm), `ListView` (`lsvEmployees`), `ImageList` & `ComboBox` chuyển chế độ xem

---

## 1. Cấu trúc Solution 3-Tier

```text
Bai5_4_QuanLyNhanSu_TreeListView/
├── Bai5_4_QuanLyNhanSu_TreeListView.sln
├── Database/ScriptDB.sql          # Script tạo CSDL OrgExplorerDB (OrgNodes & Employees)
├── DTO/OrgModels.cs               # OrgNodeDTO, EmployeeDTO
├── DAL/OrgExplorerDAL.cs          # Dữ liệu mẫu cây tổ chức 3 cấp & 10 nhân viên
├── BUS/OrgExplorerBUS.cs          # Lọc danh sách nhân viên theo Node Công ty / Phòng ban / Nhóm
├── GUI/frmOrgExplorer.cs          # SplitContainer, TreeView, ListView, ImageList & ComboBox chế độ xem
├── Images/                        # 3 ảnh chụp màn hình chức năng
└── README.md
```

---

## 2. Chức năng đã triển khai
- **`SplitContainer`:** Chia rõ 2 vùng: bên trái là `TreeView` (`tvDepartments`) phân cấp **Công ty → Phòng ban → Nhóm**; bên phải là `ListView` (`lsvEmployees`) hiển thị nhân viên thuộc Node đang chọn.
- **`ImageList`:** Nạp biểu tượng cho từng cấp Node trên `TreeView` (`imgTreeIcons`) và biểu tượng nhân viên cỡ nhỏ (`imgListSmall` 18×18) / cỡ lớn (`imgListLarge` 48×48) trên `ListView`.
- **Chế độ `Details`:** Hiển thị đầy đủ các cột: **Mã NV**, **Họ Tên**, **Chức vụ**, **Ngày vào làm** (`dd/MM/yyyy`) và **Đơn vị / Nhóm**.
- **`ComboBox` chuyển đổi chế độ xem:** Chuyển mượt giữa `Details`, `LargeIcon`, `SmallIcon`, `Tile`, `List`.

---

## 3. Ảnh chụp màn hình chức năng

1. **Hiển thị cây phân cấp tổ chức trên `TreeView` và danh sách nhân viên ở chế độ `Details`:**

   ![Chế độ Details](Images/01_treeview_details_view.png)

2. **Click chọn Node `Nhóm .NET WinForms` — tự động lọc danh sách nhân viên thuộc nhóm:**

   ![Lọc theo nhóm trên TreeView](Images/02_treeview_filter_team.png)

3. **Chuyển `ComboBox` sang chế độ `LargeIcon` hiển thị biểu tượng nhân viên từ `ImageList`:**

   ![Chế độ LargeIcon](Images/03_listview_largeicon_view.png)
