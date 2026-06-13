# 📊 Ứng dụng Quản lý Thu Chi

## Giới thiệu
Ứng dụng Windows Forms hiện đại để quản lý thu chi cá nhân/gia đình

## Tính năng chính
✅ Đăng nhập/Đăng xuất an toàn
✅ Quản lý tài khoản người dùng
✅ Quản lý ví tiền
✅ Quản lý giao dịch (thu/chi)
✅ Quản lý ngân sách
✅ Thống kê & báo cáo chi tiết
✅ Biểu đồ trực quan
✅ Xuất Excel

## Yêu cầu hệ thống
- Windows 10 trở lên
- .NET 8.0
- SQL Server 2019+
- Visual Studio 2022

## Cài đặt

### 1. Clone repository
```bash
git clone https://github.com/nenhanne6-creator/Nhan.git
cd Nhan
```

### 2. Cập nhật cơ sở dữ liệu
- Mở SQL Server Management Studio
- Chạy file `Database/QLThuChi.sql`

### 3. Cấu hình kết nối
- Chỉnh sửa `App.config` với connection string của bạn

### 4. Chạy ứng dụng
- Mở Visual Studio
- Chạy project
- Đăng nhập với tài khoản demo:
  - **Username:** admin1
  - **Password:** 123

## Cấu trúc dự án
```
QuanLyThuChi/
├── Database/          # SQL scripts
├── Models/            # Data models
├── DAL/               # Database access
├── Forms/             # Windows Forms UI
├── Properties/        # Project properties
├── Program.cs
├── Session.cs
├── App.config
└── QuanLyThuChi.csproj
```

## Tài khoản Demo
| Username | Password | Role  |
|----------|----------|-------|
| admin1   | 123      | Admin |
| admin2   | 123      | Admin |
| user1    | 123      | User  |

## Ghi chú
- Mật khẩu demo chỉ để test. Thay đổi ngay khi deploy
- Backup dữ liệu thường xuyên

---
**Phát triển bởi:** nenhanne6-creator
