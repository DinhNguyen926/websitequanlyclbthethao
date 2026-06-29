// =============================================================================
// File: Models/ClubEvent.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using System.ComponentModel.DataAnnotations;

namespace SportsClubMVC.Models;

// -----------------------------------------------------------------------------
// Lớp/Class: ClubEvent
// Model sự kiện thể thao của câu lạc bộ.
// -----------------------------------------------------------------------------
public class ClubEvent
{
    [Key]
    // Thuộc tính: EventId - Khóa chính của bảng sự kiện.
    public int EventId { get; set; }

    [Required, StringLength(200)]
    // Thuộc tính: Name - Tên của đối tượng, ví dụ tên sự kiện, lớp tập hoặc cơ sở vật chất.
    public string Name { get; set; } = string.Empty;

    [StringLength(2000)]
    // Thuộc tính: Description - Mô tả chi tiết.
    public string? Description { get; set; }

    [Required, StringLength(300)]
    // Thuộc tính: Location - Địa điểm hoặc vị trí.
    public string Location { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Required]
    // Thuộc tính: EventDate - Ngày diễn ra sự kiện.
    public DateTime EventDate { get; set; }

    [Required]
    // Thuộc tính: StartTime - Giờ bắt đầu.
    public TimeSpan StartTime { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Số lượng tối đa phải > 0")]
    // Thuộc tính: MaxParticipants - Số lượng người tham gia tối đa.
    public int MaxParticipants { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Phí tham gia phải ≥ 0")]
    // Thuộc tính: FeeVnd - Mức phí, đơn vị Việt Nam đồng.
    public decimal FeeVnd { get; set; }

    [StringLength(500)]
    // Thuộc tính: ImageUrl - Đường dẫn ảnh minh họa.
    public string? ImageUrl { get; set; }

    // Thuộc tính: Registrations - Danh sách lượt đăng ký liên quan.
    public ICollection<EventRegistration> Registrations { get; set; } = new List<EventRegistration>();
}
