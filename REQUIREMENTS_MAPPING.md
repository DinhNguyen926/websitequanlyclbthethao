# Mapping theo đề bài

## 1. Tác nhân
- Admin = Ban quản lý CLB
- Member = Thành viên

## 2. Chức năng Admin
- CRUD thành viên: `Areas/Admin/Controllers/UsersController.cs`
- CRUD sự kiện: `Areas/Admin/Controllers/EventsController.cs`
- Xem danh sách đăng ký theo sự kiện: `Areas/Admin/Controllers/RegistrationsController.cs`
- Thống kê:
  - Tổng số thành viên
  - Số sự kiện sắp diễn ra trong 7 ngày tới
  - Top 5 sự kiện có nhiều người đăng ký nhất
  - Danh sách sự kiện đã đầy

## 3. Chức năng Member
- Đăng ký / Đăng nhập: `Controllers/AccountController.cs`
- Xem danh sách sự kiện sắp diễn ra / đã diễn ra: `Controllers/EventsController.cs`
- Đăng ký sự kiện: `Controllers/RegistrationsController.cs`
- Xem sự kiện đã đăng ký: `Views/Registrations/MyEvents.cshtml`
- Hủy đăng ký nếu còn ít nhất 1 ngày: `Services/RegistrationService.cs`

## 4. Validation
- Tên sự kiện không trống: model `ClubEvent`
- Ngày sự kiện >= hôm nay khi tạo mới: `Areas/Admin/Controllers/EventsController.cs`
- Số lượng tối đa > 0: model `ClubEvent`
- Phí tham gia >= 0: model `ClubEvent`

## 5. Seed data
- 50 thành viên
- 20 sự kiện (10 đã diễn ra, 10 sắp diễn ra)
- 150 đăng ký

File: `Data/DbInitializer.cs`
