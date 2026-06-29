// =============================================================================
// File: Models/TrainingClass.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportsClubMVC.Models;

// -----------------------------------------------------------------------------
// Lớp/Class: TrainingClass
// Model lớp tập thể thao trong câu lạc bộ.
// -----------------------------------------------------------------------------
public class TrainingClass
{
    [Key]
    // Thuộc tính: ClassId - Khóa chính của bảng lớp tập hoặc khóa ngoại liên kết tới lớp tập.
    public int ClassId { get; set; }

    [Required, StringLength(200)]
    // Thuộc tính: Name - Tên của đối tượng, ví dụ tên sự kiện, lớp tập hoặc cơ sở vật chất.
    public string Name { get; set; } = string.Empty;

    [StringLength(120)]
    // Thuộc tính: SportType - Loại môn thể thao của lớp tập.
    public string? SportType { get; set; } // Ví dụ: Bóng rổ, Gym, Võ

    [StringLength(2000)]
    // Thuộc tính: Description - Mô tả chi tiết.
    public string? Description { get; set; }

    [Required]
    // Thuộc tính: DayOfWeek - Ngày học trong tuần.
    public DayOfWeek DayOfWeek { get; set; } // Lịch lặp theo tuần

    [Required]
    // Thuộc tính: StartTime - Giờ bắt đầu.
    public TimeSpan StartTime { get; set; }

    [Range(15, 600)]
    // Thuộc tính: DurationMinutes - Thời lượng buổi học tính bằng phút.
    public int DurationMinutes { get; set; } = 90;

    [Range(1, 10000)]
    // Thuộc tính: Capacity - Sức chứa tối đa.
    public int Capacity { get; set; } = 20;

    [Range(0, double.MaxValue)]
    // Thuộc tính: FeeVnd - Mức phí, đơn vị Việt Nam đồng.
    public decimal FeeVnd { get; set; } = 0;

    // Thuộc tính: IsActive - Trạng thái hoạt động của dữ liệu.
    public bool IsActive { get; set; } = true;

    // Thuộc tính: CoachId - Khóa chính của bảng huấn luyện viên hoặc khóa ngoại liên kết tới huấn luyện viên.
    public int? CoachId { get; set; }
    [ForeignKey(nameof(CoachId))]
    // Thuộc tính: Coach - Thông tin huấn luyện viên liên quan.
    public Coach? Coach { get; set; }

    // Thuộc tính: FacilityId - Khóa chính của bảng cơ sở vật chất hoặc khóa ngoại liên kết tới cơ sở vật chất.
    public int? FacilityId { get; set; }
    [ForeignKey(nameof(FacilityId))]
    // Thuộc tính: Facility - Thông tin cơ sở vật chất liên quan.
    public Facility? Facility { get; set; }

    // Thuộc tính: Enrollments - Danh sách lượt đăng ký lớp tập.
    public ICollection<ClassEnrollment> Enrollments { get; set; } = new List<ClassEnrollment>();
}
