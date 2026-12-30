using EduHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Persistence;

public class EduHubDbContext(DbContextOptions<EduHubDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(b =>
        {
            b.ToTable("members");
            b.HasKey(m => m.Id);
            b.Property(m => m.StudentId).HasMaxLength(20).IsRequired();
            b.HasIndex(m => m.StudentId).IsUnique();
            b.Property(m => m.FullName).HasMaxLength(150).IsRequired();
            b.Property(m => m.Email).HasMaxLength(200).IsRequired();
            b.HasIndex(m => m.Email).IsUnique();
        });

        modelBuilder.Entity<Club>(b =>
        {
            b.ToTable("clubs");
            b.HasKey(c => c.Id);
            b.Property(c => c.Name).HasMaxLength(150).IsRequired();
            b.Property(c => c.Description).HasMaxLength(1000);
        });

        modelBuilder.Entity<Event>(b =>
        {
            b.ToTable("events");
            b.HasKey(e => e.Id);
            b.Property(e => e.Name).HasMaxLength(200).IsRequired();
            b.Property(e => e.Description).HasMaxLength(2000);
            b.Property(e => e.Location).HasMaxLength(200);
            b.Property(e => e.Capacity).HasDefaultValue(100);
            b.HasOne<Club>()
                .WithMany()
                .HasForeignKey(e => e.ClubId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Registration>(b =>
        {
            b.ToTable("registrations");
            b.HasKey(r => r.Id);
            b.Property(r => r.Status).HasMaxLength(20).IsRequired();
            b.HasOne<Member>()
                .WithMany()
                .HasForeignKey(r => r.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne<Event>()
                .WithMany()
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(r => new { r.MemberId, r.EventId }).IsUnique();
        });
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await Clubs.AnyAsync(ct)) return;

        var clbIt = Club.Create("CLB Công nghệ thông tin", "Chia sẻ kiến thức lập trình, AI và phát triển phần mềm.");
        var clbEn = Club.Create("CLB Tiếng Anh", "Luyện giao tiếp và kỹ năng thuyết trình tiếng Anh.");
        var clbDesign = Club.Create("CLB Thiết kế", "UI/UX, đồ họa và sáng tạo nội dung số.");
        Clubs.AddRange(clbIt, clbEn, clbDesign);

        var ev1 = Event.Create(
            "Workshop EF Core & PostgreSQL",
            clbIt.Id,
            DateTime.UtcNow.AddDays(7),
            2,
            "Thực hành Entity Framework Core và tối ưu truy vấn.",
            "Phòng A101");
        var ev2 = Event.Create(
            "English Speaking Night",
            clbEn.Id,
            DateTime.UtcNow.AddDays(14),
            50,
            "Giao lưu tiếng Anh theo chủ đề.",
            "Hội trường B");
        Events.AddRange(ev1, ev2);

        var m1 = Member.Create("SV001", "Nguyễn Văn An", "an.nv@eduhub.edu.vn");
        var m2 = Member.Create("SV002", "Trần Thị Bình", "binh.tt@eduhub.edu.vn");
        var m3 = Member.Create("SV003", "Lê Hoàng Cường", "cuong.lh@eduhub.edu.vn");
        Members.AddRange(m1, m2, m3);

        await SaveChangesAsync(ct);
    }
}
