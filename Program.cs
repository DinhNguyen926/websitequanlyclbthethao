// =============================================================================
// File: Program.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using SportsClubMVC.Data;
using SportsClubMVC.Models;
using SportsClubMVC.Services;

// Khởi tạo builder để cấu hình service, database, identity và middleware cho ứng dụng.
var builder = WebApplication.CreateBuilder(args);

// Đăng ký Localization để hỗ trợ nhiều ngôn ngữ/văn hóa hiển thị.
builder.Services.AddLocalization(options => options.ResourcesPath = "Resources");

builder.Services
    .AddControllersWithViews()
    .AddViewLocalization();

// Đăng ký ApplicationDbContext và cấu hình kết nối SQL Server từ appsettings.json.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequireDigit = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireNonAlphanumeric = false;
        options.Password.RequireUppercase = false;
        options.Password.RequireLowercase = false;
        options.User.RequireUniqueEmail = true;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// Đăng ký service xử lý nghiệp vụ đăng ký sự kiện.
builder.Services.AddScoped<IRegistrationService, RegistrationService>();
// Đăng ký service xử lý nghiệp vụ đăng ký lớp tập.
builder.Services.AddScoped<IClassEnrollmentService, ClassEnrollmentService>();

// Build ứng dụng sau khi đã cấu hình đầy đủ service.
var app = builder.Build();

var supportedCultures = new[]
{
    new CultureInfo("vi-VN"),
    new CultureInfo("en-US")
};

var localizationOptions = new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture("vi-VN"),
    SupportedCultures = supportedCultures,
    SupportedUICultures = supportedCultures
};

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
// Cho phép website sử dụng file tĩnh trong wwwroot như CSS, JS, hình ảnh.
app.UseStaticFiles();

// Áp dụng cấu hình ngôn ngữ/văn hóa cho toàn bộ request.
app.UseRequestLocalization(localizationOptions);
// Bật hệ thống định tuyến để map URL tới Controller/Action.
app.UseRouting();

// Bật xác thực đăng nhập trước khi kiểm tra quyền truy cập.
app.UseAuthentication();
// Bật phân quyền để kiểm tra role Admin/Member.
app.UseAuthorization();

// Auto-migrate + seed sample data on startup (you can disable in production)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    // Tự động chạy migration và thêm dữ liệu mẫu khi project khởi động.
    await DbInitializer.MigrateAndSeedAsync(services);
}

// Cấu hình route mặc định cho các Controller ngoài khu vực Admin.
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Chạy ứng dụng web.
app.Run();
