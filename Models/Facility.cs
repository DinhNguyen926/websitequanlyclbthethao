// =============================================================================
// File: Models/Facility.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using System.ComponentModel.DataAnnotations;

namespace SportsClubMVC.Models;

// -----------------------------------------------------------------------------
// Lớp/Class: Facility
// Model cơ sở vật chất/phòng tập/sân tập của câu lạc bộ.
// -----------------------------------------------------------------------------
public class Facility
{
    [Key]
    // Thuộc tính: FacilityId - Khóa chính của bảng cơ sở vật chất hoặc khóa ngoại liên kết tới cơ sở vật chất.
    public int FacilityId { get; set; }

    [Required, StringLength(150)]
    // Thuộc tính: Name - Tên của đối tượng, ví dụ tên sự kiện, lớp tập hoặc cơ sở vật chất.
    public string Name { get; set; } = string.Empty;

    [StringLength(200)]
    // Thuộc tính: Type - Loại cơ sở vật chất.
    public string? Type { get; set; } // Ví dụ: Sân bóng, Nhà tập, Phòng yoga

    [StringLength(300)]
    // Thuộc tính: Location - Địa điểm hoặc vị trí.
    public string? Location { get; set; }

    [Range(1, 10000)]
    // Thuộc tính: Capacity - Sức chứa tối đa.
    public int Capacity { get; set; } = 30;

    [StringLength(2000)]
    // Thuộc tính: Note - Ghi chú thêm.
    public string? Note { get; set; }

    // Thuộc tính: IsActive - Trạng thái hoạt động của dữ liệu.
    public bool IsActive { get; set; } = true;

    // Thuộc tính: Classes - Danh sách lớp tập liên quan.
    public ICollection<TrainingClass> Classes { get; set; } = new List<TrainingClass>();
}
