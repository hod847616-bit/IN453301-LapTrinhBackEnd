# Ch04 — EF Core, PostgreSQL và Full API: EduHub Database (starter)

Bài tập Ch04, đánh giá theo HĐ1.3 (Bài tập chương). Đọc đề bài đầy đủ ở `../de-bai.html` và rubric ở `../rubric.html`.
CLO liên quan: CLO1, CLO2, CLO4 (và CLO5, CLO7 qua quy trình Pull Request và tự nghiên cứu).

Starter đã build được. Mọi chỗ cần bạn viết đều có `// TODO [Nhiệm vụ n]` khớp với đề bài.

## Chạy

```bash
docker compose up -d                       # PostgreSQL 16 (DB_PORT=5433 nếu cổng 5432 đã bị chiếm)
dotnet build
dotnet test                                # test mẫu của Domain chạy ngay; các test Skip là việc của bạn
dotnet ef migrations add Init --project EduHub.Infrastructure --startup-project EduHub.API
dotnet run --project EduHub.API --urls http://localhost:5000     # Swagger: http://localhost:5000/swagger
```

Cài công cụ nếu chưa có: `dotnet tool install --global dotnet-ef`.

## Danh sách TODO theo nhiệm vụ

| Nhiệm vụ | Việc cần làm | Nơi làm |
|---|---|---|
| 1. EF Core, PostgreSQL, migration, seeding (20đ) | `OnModelCreating`, `SeedAsync`, `AddDbContext`, tự động migrate khi khởi động, migration `Init` | `EduHubDbContext.cs`, `Program.cs` |
| 2. Repository và Unit of Work (15đ) | `EfUnitOfWork`, các hàm truy vấn của repository, DI | `Repositories/*.cs` |
| 3. CRUD, DTO, validation, phân trang (25đ) | `SearchAsync` (filter, order, skip/take), `EventService`, `ClubService`, `GetEventsQueryHandler`, validation trong `Requests.cs` | `EduHub.Application`, `Requests.cs` |
| 4. Registration API (15đ) | đăng ký, hủy, danh sách đăng ký, các test Moq | `RegisterForEventCommand.cs`, `RegistrationQueries.cs`, `EfRegistrationRepository.cs`, `EduHub.Tests` |
| 5. Dapper cho báo cáo (10đ) | câu SQL và `QueryAsync` | `DapperEventReportQuery.cs` |
| 6. ProblemDetails và Serilog (15đ) | `GlobalExceptionHandler`, `AddProblemDetails`, cấu hình Serilog, log có cấu trúc | `GlobalExceptionHandler.cs`, `Program.cs`, `appsettings.json` |

## Ghi chú thiết kế cần bạn trả lời trong README của repo nộp bài

1. **Vì sao dự án này có `IEventRepository` nhưng không tạo `IMemberRepository` hay generic `IRepository<T>`?**
   - **Không tạo `IMemberRepository`:** Trong phạm vi bài toán, không có nghiệp vụ CRUD riêng cho `Member`; các nhu cầu duy nhất liên quan đến `Member` là kiểm tra tồn tại (`MemberExistsAsync`) và join lấy thông tin khi xem danh sách đăng ký (`GetByEventAsync`), đều thuộc ngữ cảnh của `IRegistrationRepository` nên gộp vào đó để tránh tạo interface thừa (YAGNI).
   - **Không dùng generic `IRepository<T>`:** Mỗi entity có hợp đồng truy vấn và vòng đời khác nhau (`IEventRepository.SearchAsync` lọc theo `clubId` và sắp xếp theo `StartTime`; `IClubRepository.SearchAsync` sắp xếp theo `Name`; `IRegistrationRepository` không hỗ trợ xóa cứng). Generic `IRepository<T>` thường dẫn đến lộ `IQueryable<T>` ra lớp Application (khó mock, rò rỉ chi tiết ORM) hoặc ép buộc các phương thức không phù hợp.

2. **`IUnitOfWork` có cần thiết không khi `DbContext` đã là Unit of Work? Nêu một lý do giữ và một lý do bỏ.**
   - **Lý do giữ:** Giúp lớp `Application` không phụ thuộc trực tiếp vào EF Core (`DbContext`), tuân thủ Clean Architecture và cho phép mock `IUnitOfWork` dễ dàng trong unit test để xác minh `SaveChangesAsync` được gọi đúng số lần.
   - **Lý do bỏ:** `DbContext` đã cài đặt sẵn Unit of Work và Change Tracker; việc bọc thêm `IUnitOfWork` chỉ là lớp trung gian thừa (boilerplate) nếu dự án không có ý định đổi ORM và ưu tiên integration test với database thật.

## Quy trình nộp bài

Làm trên nhánh `feature/ch04-<mssv>`, mỗi tính năng một commit theo Conventional Commits (ví dụ `feat(db): add EF Core mappings and Init migration`), rồi mở Pull Request về `main`, mô tả đủ what, why, how to test.
