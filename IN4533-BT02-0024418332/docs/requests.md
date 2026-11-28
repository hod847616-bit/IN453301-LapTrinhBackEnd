# Kiểm thử REST API bằng `curl` – EduHub

> **Lưu ý khi chạy trên Windows PowerShell:** Thay `curl` bằng `curl.exe` và giữ nguyên dấu nháy đơn bao quanh JSON (hoặc dùng Git Bash / WSL chạy trực tiếp các lệnh bên dưới).

## 1. Xem danh sách đăng ký của một khóa học
- **Mã trạng thái dự kiến:** `200 OK` (trả `404 Not Found` nếu khóa học không tồn tại)

```bash
curl -i http://localhost:5000/api/v1/courses/2/registrations
```

---

## 2. Tạo đăng ký mới
- **Mã trạng thái dự kiến:** `201 Created` (kèm header `Location`; trả `409 Conflict` nếu thành viên đã đăng ký khóa học này)

```bash
curl -i -X POST http://localhost:5000/api/v1/courses/2/registrations \
  -H "Content-Type: application/json" \
  -d '{"memberId": 4}'
```

---

## 3. Xác nhận đăng ký
- **Mã trạng thái dự kiến:** `200 OK` (trả `404 Not Found` nếu không tìm thấy phiếu đăng ký)

```bash
curl -i -X PATCH http://localhost:5000/api/v1/registrations/2 \
  -H "Content-Type: application/json" \
  -d '{"status": "confirmed"}'
```

---

## 4. Hủy đăng ký
- **Mã trạng thái dự kiến:** `204 No Content` (trả `404 Not Found` nếu phiếu đăng ký không tồn tại)

```bash
curl -i -X DELETE http://localhost:5000/api/v1/registrations/4
```