# QNT BUS - Hệ Thống Quản Lý Đặt Vé Xe Khách

Hệ thống quản lý đặt vé xe khách cho hãng xe QNT BUS với đầy đủ các chức năng cho khách hàng, nhân viên, quản lý và admin.

## 📋 Công Nghệ Sử Dụng

- **.NET 9.0** - Framework
- **ASP.NET Core MVC** - Web Framework
- **Entity Framework Core 9.0** - ORM
- **SQL Server Express** - Database
- **Bootstrap** - Frontend Framework

## 🚀 Cài Đặt

### Yêu Cầu Hệ Thống
- .NET 9.0 SDK hoặc mới hơn
- SQL Server Express hoặc SQL Server
- Visual Studio 2022 hoặc VS Code

### Cài Đặt Database

1. Mở SQL Server Management Studio (SSMS)
2. Chạy script `QNT_Bus/Database/QNT_Bus_Database.sql` để tạo database và các bảng
3. Kiểm tra kết nối trong `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=QNT_Bus;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

### Chạy Ứng Dụng

```bash
# Restore packages
dotnet restore

# Build project
dotnet build

# Run application
dotnet run
```

Ứng dụng sẽ chạy tại: `https://localhost:5001` hoặc `http://localhost:5000`

## 📂 Cấu Trúc Dự Án

```
QNT_Bus/
├── Controllers/          # Controllers xử lý request
├── Models/              # Entity Models
├── Views/               # Razor Views
├── Data/                # DbContext và Data Access
├── Database/            # SQL Scripts
├── wwwroot/             # Static files (CSS, JS, Images)
└── Properties/          # Project settings
```

## 🗄️ Database Schema

Database sử dụng tên bảng và cột hoàn toàn bằng **Tiếng Việt** để dễ quản lý:

### Các Bảng Chính:
- **VaiTrò** - Quản lý vai trò người dùng
- **KháchHàng** - Thông tin khách hàng
- **NhânViên** - Thông tin nhân viên
- **TuyếnXe** - Tuyến đường xe chạy
- **ChuyếnXe** - Lịch trình chuyến xe
- **ĐặtVé** - Thông tin đặt vé
- **GiaoDịchThanhToán** - Giao dịch thanh toán
- **KhuyếnMãi** - Chương trình khuyến mãi

## 👥 Phân Quyền

### 1. Khách Hàng
- Đăng ký, đăng nhập
- Tìm kiếm chuyến xe
- Đặt vé và thanh toán
- Xem lịch sử đặt vé
- Đánh giá chuyến xe

### 2. Nhân Viên Phòng Vé
- Hỗ trợ khách đặt vé tại quầy
- In vé/phiếu đặt chỗ
- Xác nhận thanh toán
- Check-in khách tại bến

### 3. Quản Lý Điều Hành
- Quản lý tuyến xe, xe, chuyến xe
- Quản lý tài xế và phụ xe
- Quản lý khuyến mãi
- Xem báo cáo doanh thu

### 4. Admin Hệ Thống
- Quản lý người dùng và nhân viên
- Cấu hình hệ thống
- Xem tất cả báo cáo

## 🔐 Tài Khoản Mặc Định

- **Email:** admin@qntbus.com
- **Mã nhân viên:** ADMIN001
- **Vai trò:** Admin

> ⚠️ **Lưu ý:** Cần hash mật khẩu thực tế trong database

## 📝 Ghi Chú

- Tất cả Models sử dụng `[Table]` và `[Column]` attributes để map với tên bảng/cột tiếng Việt
- Foreign keys được cấu hình đầy đủ với các delete behaviors phù hợp
- Database sử dụng unicode (NVARCHAR) để hỗ trợ tiếng Việt

## 📧 Liên Hệ

Để biết thêm thông tin, vui lòng liên hệ team phát triển.

---

**QNT BUS** - Đồng hành cùng bạn trên mọi chặng đường!

