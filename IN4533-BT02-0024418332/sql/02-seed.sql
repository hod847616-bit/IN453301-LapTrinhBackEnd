-- 1. Thêm 4 thành viên (thành viên thứ 4 chưa đăng ký khóa nào)
INSERT INTO members (full_name, email) VALUES
    ('Nguyễn An', 'an@dthu.edu.vn'),
    ('Trần Bình', 'binh@dthu.edu.vn'),
    ('Lê Chi', 'chi@dthu.edu.vn'),
    ('Phạm Dũng', 'dung@dthu.edu.vn');

-- 2. Thêm 3 khóa học (khóa thứ 3 chưa có ai đăng ký để kiểm tra LEFT JOIN ở câu 1.4b)
INSERT INTO courses (title, capacity) VALUES
    ('Lập trình Web', 30),
    ('Cơ sở dữ liệu', 40),
    ('Trí tuệ nhân tạo', 25);

-- 3. Thêm 6 phiếu đăng ký (đủ 3 trạng thái: confirmed, pending, cancelled)
INSERT INTO registrations (member_id, course_id, status) VALUES
    (1, 1, 'confirmed'),
    (1, 2, 'pending'),
    (2, 1, 'confirmed'),
    (2, 2, 'cancelled'),
    (3, 1, 'pending'),
    (3, 2, 'confirmed');