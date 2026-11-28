# Bài tập 02: EduHub mini – Cơ sở dữ liệu PostgreSQL và REST API

- **Họ và tên:** Hồ Trí Dũng
- **MSSV:** 0024418332
- **Học phần:** IN4533 – Lập trình Back End

## 1. Cách cài đặt và kết nối PostgreSQL
- **Cách cài đặt:** Cài đặt trực tiếp PostgreSQL 18 trên Windows bằng bộ cài (installer).
- **Công cụ kết nối:** Kết nối vào cơ sở dữ liệu `eduhub` bằng công cụ đồ họa **pgAdmin 4**.

### Ảnh minh chứng kết nối thành công
![Kết nối PostgreSQL thành công](docs/images/01-postgres-connect.png)

## 2. Cách chạy các tệp SQL
Chạy lần lượt 3 tệp trong thư mục `sql/` bằng pgAdmin 4 (Query Tool):
1. `sql/01-schema.sql`: Tạo cấu trúc 3 bảng (`members`, `courses`, `registrations`).
2. `sql/02-seed.sql`: Thêm dữ liệu mẫu.
3. `sql/03-queries.sql`: Chạy các câu truy vấn thống kê.

## 3. Cách chạy Minimal API (Mục 3.2)
1. Cài đặt chuỗi kết nối PostgreSQL qua `user-secrets`:
   ```bash
   cd src/EduHub.Api
   dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=eduhub;Username=postgres;Password=<mat-khau-postgres>"
   ```
2. Khởi chạy API:
   ```bash
   dotnet run --urls http://localhost:5000
   ```

### Ảnh minh chứng kết quả gọi thử API
![Kết quả gọi thử API](docs/images/02-api-test.png)