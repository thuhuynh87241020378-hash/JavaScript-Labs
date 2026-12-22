# ASP-CORE

Bài tập cá nhân ASP.NET Core MVC.

## Cấu trúc

- `SourceCode/`: mã nguồn dự án ASP.NET Core MVC.
- `Report/`: báo cáo bài tập. Đặt `BaiTap_CaNhan_ASP_CORE_LMS.docx` tại đây khi có file.
- `images/`: ảnh minh chứng.

## Chạy dự án

Mở terminal tại `SourceCode/` và chạy:

```bash
dotnet restore
dotnet run
```

Ứng dụng dùng SQLite cho môi trường Development khi `Database:LocalDemo` bật. Dữ liệu demo được lưu tại `SourceCode/demo.db` và đã được loại khỏi Git. Với SQL Server, cấu hình `ConnectionStrings:DefaultConnection` qua User Secrets hoặc biến môi trường `ConnectionStrings__DefaultConnection`; không ghi thông tin đăng nhập vào file được commit.

Email và App Password nên được cấu hình cục bộ bằng User Secrets hoặc biến môi trường (`Email__Address`, `Email__AppPassword`). Không commit mật khẩu, khóa bí mật hay dữ liệu cá nhân nhạy cảm.
