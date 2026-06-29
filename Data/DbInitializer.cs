// =============================================================================
// File: Data/DbInitializer.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SportsClubMVC.Models;

namespace SportsClubMVC.Data;

// -----------------------------------------------------------------------------
// Lớp/Class: DbInitializer
// Lớp khởi tạo dữ liệu ban đầu: tạo role, tài khoản mẫu và dữ liệu mẫu cho hệ thống.
// -----------------------------------------------------------------------------
public static class DbInitializer
{
    // -----------------------------------------------------------------------------
    // Hàm/Method: MigrateAndSeedAsync
    // Chạy migration và thêm dữ liệu mẫu ban đầu cho hệ thống.
    // Tham số:
    //   - services: ServiceProvider dùng để lấy các service cần thiết khi khởi tạo dữ liệu.
    // Kết quả trả về:
    //   - Task/Task<T> biểu diễn thao tác bất đồng bộ và kết quả xử lý.
    // -----------------------------------------------------------------------------
    public static async Task MigrateAndSeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        // 1) Create / update DB schema by EF Core migrations.
        // Do not use EnsureCreated here because it can conflict with migrations.
        await db.Database.MigrateAsync();

        // 2) Roles
        foreach (var role in new[] { "Admin", "Member" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // 3) Default Admin
        var adminUserName = "admin";
        var adminEmail = "admin@clb.local";
        var admin = await userManager.Users.FirstOrDefaultAsync(u => u.UserName == adminUserName);
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = adminUserName,
                Email = adminEmail,
                FullName = "Ban quản lý CLB",
                PhoneNumber = "0900000000"
            };
            var res = await userManager.CreateAsync(admin, "Admin@123");
            if (res.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
        else
        {
            if (!await userManager.IsInRoleAsync(admin, "Admin"))
                await userManager.AddToRoleAsync(admin, "Admin");
        }

        var rnd = new Random(8);

        // 4) Seed Events + Members only if Events are empty (to avoid heavy reseeding)
        if (!await db.Events.AnyAsync())
        {
            // 4.1) Create 50 Members
            var members = new List<ApplicationUser>();
            for (int i = 1; i <= 50; i++)
            {
                var u = new ApplicationUser
                {
                    UserName = $"member{i:00}",
                    Email = $"member{i:00}@mail.local",
                    FullName = $"Thành viên {i:00}",
                    PhoneNumber = $"09{rnd.Next(10000000, 99999999)}",
                    DateOfBirth = DateTime.Today.AddYears(-18 - rnd.Next(0, 7)).AddDays(rnd.Next(0, 365))
                };

                var create = await userManager.CreateAsync(u, "Member@123");
                if (create.Succeeded)
                {
                    await userManager.AddToRoleAsync(u, "Member");
                    members.Add(u);
                }
            }

            // 4.2) Create 20 Events (10 past, 10 upcoming)
            var events = new List<ClubEvent>();

            for (int i = 1; i <= 10; i++)
            {
                events.Add(new ClubEvent
                {
                    Name = $"Giải đấu nội bộ #{i:00} (Đã diễn ra)",
                    Description = "Sự kiện thi đấu/giao lưu thể thao trong CLB.",
                    Location = "Sân vận động Đại Nam",
                    EventDate = DateTime.Today.AddDays(-rnd.Next(5, 120)),
                    StartTime = new TimeSpan(rnd.Next(7, 19), 0, 0),
                    MaxParticipants = rnd.Next(10, 40),
                    FeeVnd = rnd.Next(0, 5) * 10000,
                    ImageUrl = null
                });
            }

            for (int i = 1; i <= 10; i++)
            {
                events.Add(new ClubEvent
                {
                    Name = $"Buổi tập/giải đấu #{i:00} (Sắp diễn ra)",
                    Description = "Sự kiện rèn luyện kỹ năng, giao lưu thành viên.",
                    Location = "Nhà đa năng Đại Nam",
                    EventDate = DateTime.Today.AddDays(rnd.Next(2, 90)),
                    StartTime = new TimeSpan(rnd.Next(7, 19), 0, 0),
                    MaxParticipants = rnd.Next(10, 40),
                    FeeVnd = rnd.Next(0, 10) * 10000,
                    ImageUrl = null
                });
            }

            db.Events.AddRange(events);
            await db.SaveChangesAsync();

            // 4.3) Create 150 registrations (respect constraints) - only upcoming events
            var upcomingEvents = events.Where(e => e.EventDate.Date >= DateTime.Today).ToList();

            var pairSet = new HashSet<(string memberId, int eventId)>();
            int attempts = 0;
            int created = 0;

            while (created < 150 && attempts < 3000)
            {
                attempts++;
                var member = members[rnd.Next(members.Count)];
                var evt = upcomingEvents[rnd.Next(upcomingEvents.Count)];

                var key = (member.Id, evt.EventId);
                if (pairSet.Contains(key)) continue;

                var currentCount = await db.EventRegistrations.CountAsync(r => r.EventId == evt.EventId && r.Status == RegistrationStatus.Registered);
                if (currentCount >= evt.MaxParticipants) continue;

                db.EventRegistrations.Add(new EventRegistration
                {
                    MemberId = member.Id,
                    EventId = evt.EventId,
                    RegisteredAt = DateTime.Now.AddDays(-rnd.Next(0, 10)),
                    Status = RegistrationStatus.Registered
                });

                pairSet.Add(key);
                created++;

                if (created % 25 == 0)
                    await db.SaveChangesAsync();
            }

            await db.SaveChangesAsync();
        }


        // 4.x) Attach gallery images for upcoming events if they are still empty
        var upcomingGallery = new[]
        {
            "/images/events/event01.png",
            "/images/events/event02.png",
            "/images/events/event03.png",
            "/images/events/event04.png",
            "/images/events/event05.png",
            "/images/events/event06.png",
            "/images/events/event07.png",
            "/images/events/event08.png",
            "/images/events/event09.png",
            "/images/events/event10.png"
        };

        var upcomingToDecorate = await db.Events
            .Where(e => e.EventDate.Date >= DateTime.Today)
            .OrderBy(e => e.EventDate)
            .ThenBy(e => e.EventId)
            .ToListAsync();

        for (int i = 0; i < upcomingToDecorate.Count; i++)
        {
            var current = upcomingToDecorate[i].ImageUrl;
            if (string.IsNullOrWhiteSpace(current) || current.Contains("/images/events/default", StringComparison.OrdinalIgnoreCase))
            {
                upcomingToDecorate[i].ImageUrl = upcomingGallery[i % upcomingGallery.Length];
            }
        }

        await db.SaveChangesAsync();
        // 5) Seed Coaches / Facilities / Classes if empty (safe for existing DBs)
        if (!await db.Coaches.AnyAsync())
        {
            db.Coaches.AddRange(
                new Coach { FullName = "Nguyễn Văn Hùng", Specialty = "Bóng đá", Phone = "0901111111", IsActive = true },
                new Coach { FullName = "Trần Thị Mai", Specialty = "Yoga", Phone = "0902222222", IsActive = true },
                new Coach { FullName = "Lê Quốc Bảo", Specialty = "Gym", Phone = "0903333333", IsActive = true },
                new Coach { FullName = "Phạm Minh Khoa", Specialty = "Cầu lông", Phone = "0904444444", IsActive = true },
                new Coach { FullName = "Hoàng Anh Tuấn", Specialty = "Bóng rổ", Phone = "0905555555", IsActive = true }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.Facilities.AnyAsync())
        {
            db.Facilities.AddRange(
                new Facility { Name = "Sân bóng A", Type = "Sân bóng", Location = "Cơ sở 1", Capacity = 40, IsActive = true },
                new Facility { Name = "Sân bóng B", Type = "Sân bóng", Location = "Cơ sở 1", Capacity = 30, IsActive = true },
                new Facility { Name = "Nhà đa năng", Type = "Nhà tập", Location = "Cơ sở 2", Capacity = 80, IsActive = true },
                new Facility { Name = "Phòng Yoga", Type = "Phòng yoga", Location = "Cơ sở 2", Capacity = 25, IsActive = true },
                new Facility { Name = "Phòng Gym", Type = "Phòng gym", Location = "Cơ sở 3", Capacity = 60, IsActive = true }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.TrainingClasses.AnyAsync())
        {
            var coaches = await db.Coaches.OrderBy(c => c.CoachId).ToListAsync();
            var facilities = await db.Facilities.OrderBy(f => f.FacilityId).ToListAsync();

            int? coachId(int idx) => coaches.Count > idx ? coaches[idx].CoachId : null;
            int? facilityId(int idx) => facilities.Count > idx ? facilities[idx].FacilityId : null;

            db.TrainingClasses.AddRange(
                new TrainingClass
                {
                    Name = "Bóng đá cơ bản",
                    SportType = "Bóng đá",
                    DayOfWeek = DayOfWeek.Monday,
                    StartTime = new TimeSpan(18, 0, 0),
                    DurationMinutes = 90,
                    Capacity = 25,
                    FeeVnd = 0,
                    CoachId = coachId(0),
                    FacilityId = facilityId(0),
                    IsActive = true,
                    Description = "Lớp kỹ thuật cơ bản + thể lực."
                },
                new TrainingClass
                {
                    Name = "Yoga thư giãn",
                    SportType = "Yoga",
                    DayOfWeek = DayOfWeek.Wednesday,
                    StartTime = new TimeSpan(19, 0, 0),
                    DurationMinutes = 60,
                    Capacity = 20,
                    FeeVnd = 30000,
                    CoachId = coachId(1),
                    FacilityId = facilityId(3),
                    IsActive = true
                },
                new TrainingClass
                {
                    Name = "Gym tăng cơ",
                    SportType = "Gym",
                    DayOfWeek = DayOfWeek.Friday,
                    StartTime = new TimeSpan(18, 30, 0),
                    DurationMinutes = 90,
                    Capacity = 30,
                    FeeVnd = 50000,
                    CoachId = coachId(2),
                    FacilityId = facilityId(4),
                    IsActive = true
                },
                new TrainingClass
                {
                    Name = "Cầu lông nâng cao",
                    SportType = "Cầu lông",
                    DayOfWeek = DayOfWeek.Saturday,
                    StartTime = new TimeSpan(8, 0, 0),
                    DurationMinutes = 120,
                    Capacity = 20,
                    FeeVnd = 20000,
                    CoachId = coachId(3),
                    FacilityId = facilityId(2),
                    IsActive = true
                },
                new TrainingClass
                {
                    Name = "Bóng rổ kỹ thuật",
                    SportType = "Bóng rổ",
                    DayOfWeek = DayOfWeek.Sunday,
                    StartTime = new TimeSpan(16, 0, 0),
                    DurationMinutes = 90,
                    Capacity = 25,
                    FeeVnd = 0,
                    CoachId = coachId(4),
                    FacilityId = facilityId(2),
                    IsActive = true
                }
            );

            await db.SaveChangesAsync();
        }

        if (!await db.ClassEnrollments.AnyAsync())
        {
            var classes = await db.TrainingClasses.Where(c => c.IsActive).ToListAsync();
            if (classes.Count == 0) return;

            var members = await userManager.Users
                .Where(u => u.UserName != adminUserName)
                .Take(40)
                .ToListAsync();

            var pairSet = new HashSet<(string memberId, int classId)>();
            int attempts = 0;
            int created = 0;

            while (created < 100 && attempts < 3000 && members.Count > 0)
            {
                attempts++;
                var member = members[rnd.Next(members.Count)];
                var cls = classes[rnd.Next(classes.Count)];

                var key = (member.Id, cls.ClassId);
                if (pairSet.Contains(key)) continue;

                var currentCount = await db.ClassEnrollments.CountAsync(e => e.ClassId == cls.ClassId && e.Status == EnrollmentStatus.Enrolled);
                if (currentCount >= cls.Capacity) continue;

                db.ClassEnrollments.Add(new ClassEnrollment
                {
                    MemberId = member.Id,
                    ClassId = cls.ClassId,
                    EnrolledAt = DateTime.Now.AddDays(-rnd.Next(0, 14)),
                    Status = EnrollmentStatus.Enrolled
                });

                pairSet.Add(key);
                created++;

                if (created % 25 == 0)
                    await db.SaveChangesAsync();
            }

            await db.SaveChangesAsync();
        }
    }
}
