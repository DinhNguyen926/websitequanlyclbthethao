# SportsClubMVC - Website quản lý Câu lạc bộ Thể thao (ASP.NET Core MVC + EF Core + Identity)

## 1) Chức năng theo tác nhân
### Admin (Ban quản lý CLB)
- CRUD Thành viên
- CRUD Sự kiện
- Xem danh sách đăng ký theo sự kiện (tên, SĐT, email)
- Thống kê:
  - Tổng số thành viên
  - Số sự kiện sắp diễn ra trong 7 ngày tới
  - Top 5 sự kiện có nhiều người đăng ký nhất
  - Danh sách sự kiện đã đầy

### Member (Thành viên)
- Đăng ký / Đăng nhập
- Xem danh sách sự kiện: sắp diễn ra / đã diễn ra
- Đăng ký tham gia sự kiện (kiểm tra trùng, kiểm tra số lượng tối đa)
- Xem danh sách sự kiện đã đăng ký
- Hủy đăng ký trước 1 ngày (EventDate - Today >= 1)


## 1.1) Mở rộng: Quản lý Lớp tập (Training Classes)
### Admin
- CRUD Huấn luyện viên (HLV)
- CRUD Sân/Cơ sở tập luyện
- CRUD Lớp tập (lịch theo tuần: Thứ + giờ bắt đầu + thời lượng)
- Xem danh sách đăng ký lớp (lọc theo lớp)
- Dashboard bổ sung: tổng HLV, tổng sân/cơ sở, số lớp đang hoạt động

### Member
- Xem danh sách lớp tập
- Xem chi tiết lớp (HLV, sân, lịch, sức chứa)
- Đăng ký lớp (kiểm tra trùng, kiểm tra sức chứa)
- Xem “Lớp của tôi”
- Hủy đăng ký lớp (chỉ được hủy khi còn >= 1 ngày trước buổi tập tiếp theo)

## 2.1) CSDL (mở rộng)
- Coach: CoachId, FullName, Phone, Email, Specialty, Bio, IsActive
- Facility: FacilityId, Name, Type, Location, Capacity, Note, IsActive
- TrainingClass: ClassId, Name, SportType, Description, DayOfWeek, StartTime, DurationMinutes, Capacity, FeeVnd, IsActive, CoachId, FacilityId
- ClassEnrollment: EnrollmentId, MemberId, ClassId, EnrolledAt, Status

Ràng buộc:
- Không trùng MemberId + ClassId (unique index).
- Số lượng đăng ký (Status=Enrolled) không vượt Capacity (check trong service).

## 5.1) Đường dẫn (mở rộng)
- Lớp tập: `/Classes`
- Lớp của tôi: `/ClassEnrollments/MyClasses`
- Admin HLV: `/Admin/Coaches`
- Admin Sân/Cơ sở: `/Admin/Facilities`
- Admin Lớp tập: `/Admin/Classes`
- Admin Đăng ký lớp: `/Admin/ClassEnrollments`

## 2) CSDL
- Identity Users (ApplicationUser): UserName, PasswordHash, FullName, DateOfBirth, PhoneNumber, Email, Role (Admin/Member)
- ClubEvent: EventId, Name, Description, Location, EventDate, StartTime, MaxParticipants, FeeVnd, ImageUrl
- EventRegistration: RegistrationId, MemberId, EventId, RegisteredAt, Status

Ràng buộc:
- Không trùng MemberId + EventId (unique index).
- Số lượng đăng ký (Status=Registered) không vượt MaxParticipants (check trong service).
- Chỉ hủy khi còn ít nhất 1 ngày (check trong service).

## 3) Tài khoản mẫu (seed)
- Admin: `admin` / `Admin@123`
- Member: `member01` / `Member@123`

## 4) Chạy dự án (Visual Studio 2022)
1. Mở solution: tạo mới **Blank Solution** rồi Add > Existing Project... chọn `SportsClubMVC.csproj` (hoặc mở trực tiếp thư mục).
2. Sửa connection string trong `appsettings.json` nếu cần.
3. Mở Package Manager Console:
   - `Update-Database`  (áp dụng migrations: Init + AddTrainingClasses)
4. Run (F5).

> Lưu ý: Lần chạy đầu có **seed dữ liệu mẫu** 50 members, 20 events, 150 registrations.

## 5) Đường dẫn
- Trang chủ: `/`
- Sự kiện: `/Events`
- Đăng nhập: `/Account/Login`
- Admin Dashboard: `/Admin/Dashboard`
