# Phân tích vi phạm SOLID trong ClubManager

File: `Ch02.Refactor/ClubManager.cs`

Số dòng tính theo file `ClubManager.cs` gốc trong commit `chore: add ch02 starter` (file này đã được xóa sau khi refactor).

| # | Vị trí | Nguyên tắc | Vấn đề | Hậu quả | Hướng sửa |
|---|---|---|---|---|---|
| 1 | `CreateClub`, dòng 35–64 | SRP | Một method vừa kiểm tra dữ liệu, lưu CLB, ghi log, vừa gửi thông báo. | Có nhiều lý do để sửa cùng một method; sửa phần này dễ làm hỏng phần khác, khó test riêng. | Đưa luật kiểm tra vào `Club`, tách `ClubService`, `IClubRepository`, `IAppLogger`, `INotificationService`. |
| 2 | `CreateClub`, dòng 52–63 | OCP | Chọn cách gửi thông báo bằng chuỗi `if/else` theo đuôi email. | Thêm kênh mới phải sửa code đang chạy. | Dùng Factory tạo `INotificationService` theo `NotificationChannel`. |
| 3 | Dòng 48, 79, 94, 111 | DIP | Gọi trực tiếp `File.AppendAllText`, phụ thuộc vào việc ghi file cụ thể. | Muốn đổi nơi ghi log phải sửa nhiều chỗ; chạy test sẽ ghi file thật. | Phụ thuộc vào `IAppLogger`, truyền qua constructor. |
| 4 | Dòng 30–31 | DIP | Nghiệp vụ thao tác thẳng trên `List<Club>` và `List<Member>`. | Muốn chuyển sang cơ sở dữ liệu phải sửa cả lớp nghiệp vụ. | Dùng `IClubRepository` và repository cho thành viên. |
| 5 | `CreateEvent`, dòng 88–100 | SRP, OCP | Vừa tạo sự kiện vừa tự gửi thông báo cho từng thành viên. | Thêm bên cần nhận thông báo phải sửa `CreateEvent`. | Dùng Observer (`IEventObserver`). |
| 6 | `PrintClubReport`, dòng 103–113 | SRP, OCP | Báo cáo gắn cứng với console và còn ghi log ra file. | Muốn xuất CSV phải sửa method. | Dùng Strategy (`IReportStrategy`). |
