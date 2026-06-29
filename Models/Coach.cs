// =============================================================================
// File: Models/Coach.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using System.ComponentModel.DataAnnotations;

namespace SportsClubMVC.Models;

// -----------------------------------------------------------------------------
// Lớp/Class: Coach
// Model huấn luyện viên phụ trách các lớp tập.
// -----------------------------------------------------------------------------
public class Coach
{
    [Key]
    // Thuộc tính: CoachId - Khóa chính của bảng huấn luyện viên hoặc khóa ngoại liên kết tới huấn luyện viên.
    public int CoachId { get; set; }

    [Required, StringLength(120)]
    // Thuộc tính: FullName - Họ và tên đầy đủ.
    public string FullName { get; set; } = string.Empty;

    [StringLength(50)]
    // Thuộc tính: Phone - Số điện thoại liên hệ.
    public string? Phone { get; set; }

    [EmailAddress, StringLength(120)]
    // Thuộc tính: Email - Email của người dùng.
    public string? Email { get; set; }

    [StringLength(120)]
    // Thuộc tính: Specialty - Chuyên môn của huấn luyện viên.
    public string? Specialty { get; set; } // VD: Bóng đá, Cầu lông...

    [StringLength(2000)]
    // Thuộc tính: Bio - Thông tin giới thiệu ngắn.
    public string? Bio { get; set; }

    // Thuộc tính: IsActive - Trạng thái hoạt động của dữ liệu.
    public bool IsActive { get; set; } = true;

    // Thuộc tính: Classes - Danh sách lớp tập liên quan.
    public ICollection<TrainingClass> Classes { get; set; } = new List<TrainingClass>();
}
