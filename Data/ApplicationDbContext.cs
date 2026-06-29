// =============================================================================
// File: Data/ApplicationDbContext.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SportsClubMVC.Models;

namespace SportsClubMVC.Data;

// -----------------------------------------------------------------------------
// Lớp/Class: ApplicationDbContext
// Lớp DbContext trung tâm, đại diện cho kết nối giữa project và cơ sở dữ liệu SQL Server.
// -----------------------------------------------------------------------------
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    // -----------------------------------------------------------------------------
    // Constructor: ApplicationDbContext
    // Nhận các dependency cần thiết thông qua Dependency Injection.
    // Các dependency được gán vào biến private để dùng trong các hàm của controller/service.
    // -----------------------------------------------------------------------------
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    // DbSet Events ánh xạ tới bảng dữ liệu chứa các đối tượng ClubEvent.
    public DbSet<ClubEvent> Events => Set<ClubEvent>();
    // DbSet EventRegistrations ánh xạ tới bảng dữ liệu chứa các đối tượng EventRegistration.
    public DbSet<EventRegistration> EventRegistrations => Set<EventRegistration>();

    // DbSet Coaches ánh xạ tới bảng dữ liệu chứa các đối tượng Coach.
    public DbSet<Coach> Coaches => Set<Coach>();
    // DbSet Facilities ánh xạ tới bảng dữ liệu chứa các đối tượng Facility.
    public DbSet<Facility> Facilities => Set<Facility>();
    // DbSet TrainingClasses ánh xạ tới bảng dữ liệu chứa các đối tượng TrainingClass.
    public DbSet<TrainingClass> TrainingClasses => Set<TrainingClass>();
    // DbSet ClassEnrollments ánh xạ tới bảng dữ liệu chứa các đối tượng ClassEnrollment.
    public DbSet<ClassEnrollment> ClassEnrollments => Set<ClassEnrollment>();

    // -----------------------------------------------------------------------------
    // Hàm/Method: OnModelCreating
    // Cấu hình quan hệ, ràng buộc và quy tắc dữ liệu cho Entity Framework Core.
    // Tham số:
    //   - builder: Đối tượng ModelBuilder dùng để cấu hình mô hình dữ liệu.
    // Kết quả trả về:
    //   - Giá trị kiểu override void.
    // -----------------------------------------------------------------------------
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<EventRegistration>()
            .HasIndex(r => new { r.MemberId, r.EventId })
            .IsUnique();

        builder.Entity<ClassEnrollment>()
            .HasIndex(r => new { r.MemberId, r.ClassId })
            .IsUnique();

        builder.Entity<ClubEvent>()
            .Property(e => e.FeeVnd)
            .HasColumnType("decimal(18,0)");

        builder.Entity<TrainingClass>()
            .Property(e => e.FeeVnd)
            .HasColumnType("decimal(18,0)");

        builder.Entity<ClubEvent>()
            .Property(e => e.StartTime)
            .HasConversion(
                v => v.ToString(),
                v => TimeSpan.Parse(v));

        builder.Entity<TrainingClass>()
            .Property(e => e.StartTime)
            .HasConversion(
                v => v.ToString(),
                v => TimeSpan.Parse(v));

        builder.Entity<TrainingClass>()
            .Property(e => e.DayOfWeek)
            .HasConversion<int>();
    }
}
