// =============================================================================
// File: ViewModels/AdminUserEditViewModel.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using System.ComponentModel.DataAnnotations;

namespace SportsClubMVC.ViewModels;

// -----------------------------------------------------------------------------
// Lớp/Class: AdminUserEditViewModel
// ViewModel dùng cho Admin tạo hoặc chỉnh sửa tài khoản người dùng.
// -----------------------------------------------------------------------------
public class AdminUserEditViewModel
{
    // Thuộc tính: Id - Mã định danh người dùng trong hệ thống Identity.
    public string Id { get; set; } = string.Empty;

    [Required, StringLength(50)]
    // Thuộc tính: UserName - Tên đăng nhập của người dùng.
    public string UserName { get; set; } = string.Empty;

    [Required, EmailAddress]
    // Thuộc tính: Email - Email của người dùng.
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100)]
    // Thuộc tính: FullName - Họ và tên đầy đủ.
    public string FullName { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    // Thuộc tính: DateOfBirth - Ngày sinh, có thể để trống.
    public DateTime? DateOfBirth { get; set; }

    [Phone]
    // Thuộc tính: PhoneNumber - Số điện thoại, có thể để trống.
    public string? PhoneNumber { get; set; }

    [Required]
    // Thuộc tính: Role - Vai trò của người dùng, ví dụ Admin hoặc Member.
    public string Role { get; set; } = "Member";

    // Only used on Create
    [DataType(DataType.Password)]
    // Thuộc tính: Password - Mật khẩu dùng khi đăng ký hoặc tạo tài khoản.
    public string? Password { get; set; }
}
