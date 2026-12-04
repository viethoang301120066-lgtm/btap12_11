# BÀI 5.1: FORM ĐĂNG KÝ TÀI KHOẢN VÀ BẮT LỖI GIAO DIỆN (ERRORPROVIDER)

## Thông tin sinh viên
- **Họ và tên:** Đỗ Việt Hoàng
- **Mã sinh viên (MSV):** `24810310199`
- **Chủ đề:** Các Control nhập liệu cơ bản (`TextBox`, `DateTimePicker`, `RadioButton`, `CheckBox`) & Kiểm tra hợp lệ dữ liệu bằng `ErrorProvider` (`epCheck`)

---

## 1. Cấu trúc Solution 3-Tier

```text
Bai5_1_DangKyTaiKhoan/
├── Bai5_1_DangKyTaiKhoan.sln
├── Database/ScriptDB.sql         # Script tạo CSDL UserRegistrationDB
├── DTO/AccountDTO.cs             # Thực thể tài khoản đăng ký
├── DAL/AccountDAL.cs             # Kiểm tra trùng & lưu tài khoản
├── BUS/AccountBUS.cs             # Tính tuổi chính xác & xử lý đăng ký
├── GUI/frmRegisterAccount.cs     # Form đăng ký, UseSystemPasswordChar, epCheck (ErrorProvider)
├── Images/                       # 3 ảnh chụp màn hình chức năng
└── README.md
```

---

## 2. Chức năng đã triển khai
- **Nhóm thông tin cá nhân:** Tên đăng nhập, Mật khẩu và Xác nhận mật khẩu (`UseSystemPasswordChar = true`).
- **Nhóm thông tin bổ sung:** Ngày sinh (`DateTimePicker` định dạng `dd/MM/yyyy`), Giới tính (`RadioButton`: Nam / Nữ / Khác), Điều khoản dịch vụ (`CheckBox`).
- **Kiểm tra hợp lệ bằng `ErrorProvider` (`epCheck`):**
  1. Tên đăng nhập và Mật khẩu không được để trống.
  2. Mật khẩu xác nhận phải trùng khớp với Mật khẩu ban đầu.
  3. Độ tuổi tính từ Ngày sinh phải `>= 18` tuổi.
  4. Bắt buộc tích chọn đồng ý Điều khoản dịch vụ.
- Hiển thị icon cảnh báo ngay cạnh từng ô vi phạm; khi hợp lệ hoàn toàn thì hiển thị `MessageBox` thông báo đăng ký thành công.

---

## 3. Ảnh chụp màn hình chức năng

1. **Giao diện khởi động Form Đăng ký Tài khoản:**

   ![Giao diện khởi động Bài 5.1](Images/01_register_startup.png)

2. **Bắt lỗi trực tiếp bên cạnh các ô nhập sai bằng `ErrorProvider` (`epCheck`):**

   ![Bắt lỗi ErrorProvider](Images/02_register_errorprovider.png)

3. **Đăng ký hợp lệ và hiển thị `MessageBox` thông báo thành công:**

   ![Đăng ký thành công](Images/03_register_success.png)
