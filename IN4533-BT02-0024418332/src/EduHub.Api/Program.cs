using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

string GetConnStr(IConfiguration config) =>
    config.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Chưa cấu hình ConnectionStrings:Default trong user-secrets.");

// 1. GET: Xem danh sách đăng ký của một khóa học
app.MapGet("/api/v1/courses/{courseId:int}/registrations", async (int courseId, IConfiguration config) =>
{
    await using var conn = new NpgsqlConnection(GetConnStr(config));
    await conn.OpenAsync();

    const string sql = """
        SELECT r.id, r.member_id, m.full_name, r.course_id, r.status, r.registered_at
        FROM registrations r
        JOIN members m ON m.id = r.member_id
        WHERE r.course_id = @courseId
        ORDER BY r.id;
        """;

    await using var cmd = new NpgsqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("@courseId", courseId);

    var list = new List<object>();
    await using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        list.Add(new
        {
            id = reader.GetInt32(0),
            memberId = reader.GetInt32(1),
            fullName = reader.GetString(2),
            courseId = reader.GetInt32(3),
            status = reader.GetString(4),
            registeredAt = reader.GetDateTime(5)
        });
    }

    return Results.Ok(list);
});

// 2. POST: Tạo đăng ký mới cho một khóa học
app.MapPost("/api/v1/courses/{courseId:int}/registrations", async (int courseId, CreateRegistrationRequest req, IConfiguration config) =>
{
    await using var conn = new NpgsqlConnection(GetConnStr(config));
    await conn.OpenAsync();

    const string sql = """
        INSERT INTO registrations (member_id, course_id)
        VALUES (@memberId, @courseId)
        RETURNING id, member_id, course_id, status, registered_at;
        """;

    try
    {
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@memberId", req.MemberId);
        cmd.Parameters.AddWithValue("@courseId", courseId);

        await using var reader = await cmd.ExecuteReaderAsync();
        await reader.ReadAsync();

        var created = new
        {
            id = reader.GetInt32(0),
            memberId = reader.GetInt32(1),
            courseId = reader.GetInt32(2),
            status = reader.GetString(3),
            registeredAt = reader.GetDateTime(4)
        };

        return Results.Created($"/api/v1/registrations/{created.id}", created);
    }
    catch (PostgresException ex) when (ex.SqlState == "23505") // Trùng UNIQUE (member_id, course_id)
    {
        return Results.Problem(
            type: "https://eduhub.example/errors/already-registered",
            title: "Đã đăng ký khóa học này",
            statusCode: StatusCodes.Status409Conflict,
            detail: $"Thành viên {req.MemberId} đã có phiếu đăng ký khóa học {courseId}."
        );
    }
    catch (PostgresException ex) when (ex.SqlState == "23503") // Không tồn tại member_id hoặc course_id
    {
        return Results.Problem(
            title: "Không tìm thấy tài nguyên",
            statusCode: StatusCodes.Status404NotFound,
            detail: "Thành viên hoặc khóa học không tồn tại."
        );
    }
});

app.Run();

record CreateRegistrationRequest(int MemberId);