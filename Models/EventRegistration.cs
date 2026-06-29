// =============================================================================
// File: Models/EventRegistration.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportsClubMVC.Models;

// -----------------------------------------------------------------------------
// Enum: RegistrationStatus
// Enum mô tả trạng thái đăng ký sự kiện.
// -----------------------------------------------------------------------------
public enum RegistrationStatus
{
    Registered = 1,
    Cancelled = 2
}

// -----------------------------------------------------------------------------
// Lớp/Class: EventRegistration
// Model lưu thông tin thành viên đăng ký tham gia sự kiện.
// -----------------------------------------------------------------------------
public class EventRegistration
{
    [Key]
    // Thuộc tính: RegistrationId - Khóa chính của bảng đăng ký sự kiện.
    public int RegistrationId { get; set; }

    [Required]
    // Thuộc tính: MemberId - Khóa ngoại liên kết tới người dùng/thành viên.
    public string MemberId { get; set; } = string.Empty;

    [ForeignKey(nameof(MemberId))]
    // Thuộc tính: Member - Thông tin thành viên liên quan.
    public ApplicationUser? Member { get; set; }

    [Required]
    // Thuộc tính: EventId - Khóa chính của bảng sự kiện.
    public int EventId { get; set; }

    [ForeignKey(nameof(EventId))]
    // Thuộc tính: Event - Thông tin sự kiện liên quan.
    public ClubEvent? Event { get; set; }

    [Required]
    // Thuộc tính: RegisteredAt - Thời điểm đăng ký sự kiện.
    public DateTime RegisteredAt { get; set; }

    [Required]
    // Thuộc tính: Status - Trạng thái đăng ký hiện tại.
    public RegistrationStatus Status { get; set; } = RegistrationStatus.Registered;
}
