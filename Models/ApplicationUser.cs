// =============================================================================
// File: Models/ApplicationUser.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace SportsClubMVC.Models;

// -----------------------------------------------------------------------------
// Lớp/Class: ApplicationUser
// Model người dùng của hệ thống, kế thừa IdentityUser để dùng đăng nhập, đăng ký và phân quyền.
// -----------------------------------------------------------------------------
public class ApplicationUser : IdentityUser
{
    [Required, StringLength(100)]
    // Thuộc tính: FullName - Họ và tên đầy đủ.
    public string FullName { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    // Thuộc tính: DateOfBirth - Ngày sinh, có thể để trống.
    public DateTime? DateOfBirth { get; set; }

    // PhoneNumber, Email are inherited from IdentityUser
}
