# Thiết kế RESTful API – EduHub (Registrations)

## 2.1. Bảng thiết kế các endpoint cho `registrations`

| Chức năng | Method | URI | Mã thành công | Các mã lỗi có thể gặp | Ghi chú |
| :--- | :--- | :--- | :--- | :--- | :--- |
| Xem danh sách đăng ký của một khóa học | `GET` | `/api/v1/courses/{courseId}/registrations` | `200 OK` | `400 Bad Request`, `404 Not Found` | Trả về mảng các phiếu đăng ký của khóa học |
| Tạo đăng ký mới | `POST` | `/api/v1/courses/{courseId}/registrations` | `201 Created` | `400 Bad Request`, `404 Not Found`, `409 Conflict`, `422 Unprocessable Entity` | Kèm header `Location`; trả `409` nếu trùng đăng ký hoặc khóa đã đầy |
| Xác nhận đăng ký | `PATCH` | `/api/v1/registrations/{id}` | `200 OK` | `400 Bad Request`, `404 Not Found`, `409 Conflict` | Body gửi `{"status": "confirmed"}` để cập nhật một phần tài nguyên |
| Hủy đăng ký | `DELETE` | `/api/v1/registrations/{id}` | `204 No Content` | `404 Not Found`, `409 Conflict` | Xóa/hủy phiếu đăng ký, không trả về nội dung body |

---

## 2.2. JSON Request và Response mẫu cho chức năng tạo đăng ký

### Request
```http
POST /api/v1/courses/2/registrations HTTP/1.1
Host: localhost:5000
Content-Type: application/json
Accept: application/json

{
  "memberId": 3
}
```

### Response thành công (`201 Created`)
```http
HTTP/1.1 201 Created
Location: /api/v1/registrations/7
Content-Type: application/json

{
  "id": 7,
  "memberId": 3,
  "courseId": 2,
  "status": "pending",
  "registeredAt": "2026-11-25T13:20:00Z"
}
```

### Response lỗi – Trùng đăng ký (`409 Conflict`, Problem Details RFC 9457)
```http
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{
  "type": "https://eduhub.example/errors/already-registered",
  "title": "Đã đăng ký khóa học này",
  "status": 409,
  "detail": "Thành viên 3 đã có phiếu đăng ký khóa học 2."
}
```
