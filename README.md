# User Authentication System Simulation 🔐

Dự án mô phỏng quá trình quản lý tài khoản người dùng, tập trung vào tư duy bảo mật dữ liệu.

## ✨ Tính năng
- **Đăng ký:** Tạo tài khoản mới với tên đăng nhập duy nhất.
- **Mã hóa mật khẩu:** Sử dụng kỹ thuật đảo ngược và chèn chuỗi (Salt) để mật khẩu không bị lộ dưới dạng văn bản thuần túy.
- **Đăng nhập:** Xác thực người dùng dựa trên dữ liệu đã lưu trữ.

## 🛠 Công nghệ & Tư duy
- **Encapsulation:** Đóng gói thông tin người dùng vào class `User`.
- **Security Logic:** Giả lập quá trình Hashing mật khẩu trước khi lưu vào hệ thống.