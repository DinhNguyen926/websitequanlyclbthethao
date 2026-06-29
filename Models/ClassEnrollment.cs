// =============================================================================
// File: Models/ClassEnrollment.cs
// Mục đích: mã nguồn đã được bổ sung chú thích theo yêu cầu thực hành.
// Các chú thích tập trung vào file, class/module, hàm/action và thuộc tính chính.
// =============================================================================
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportsClubMVC.Models;

// -----------------------------------------------------------------------------
// Enum: EnrollmentStatus
// Enum mô tả trạng thái đăng ký lớp tập.
// -----------------------------------------------------------------------------
public enum EnrollmentStatus
{
    Enrolled = 1,
    Cancelled = 2
}

// -----------------------------------------------------------------------------
// Lớp/Class: ClassEnrollment
// Model lưu thông tin thành viên đăng ký lớp tập.
// -----------------------------------------------------------------------------
public class ClassEnrollment
{
    [Key]
    // Thuộc tính: EnrollmentId - Khóa chính của bảng đăng ký lớp tập.
    public int EnrollmentId { get; set; }

    [Required]
    // Thuộc tính: MemberId - Khóa ngoại liên kết tới người dùng/thành viên.
    public string MemberId { get; set; } = string.Empty;

    [ForeignKey(nameof(MemberId))]
    // Thuộc tính: Member - Thông tin thành viên liên quan.
    public ApplicationUser? Member { get; set; }

    [Required]
    // Thuộc tính: ClassId - Khóa chính của bảng lớp tập hoặc khóa ngoại liên kết tới lớp tập.
    public int ClassId { get; set; }

    [ForeignKey(nameof(ClassId))]
    // Thuộc tính: Class - Thuộc tính Class dùng để lưu dữ liệu của model/viewmodel.
    public TrainingClass? Class { get; set; }

    [Required]
    // Thuộc tính: EnrolledAt - Thuộc tính EnrolledAt dùng để lưu dữ liệu của model/viewmodel.
    public DateTime EnrolledAt { get; set; }

    [Required]
    // Thuộc tính: Status - Trạng thái đăng ký hiện tại.
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Enrolled;
}
