using System.Text;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Patterns.Strategies;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;

Console.OutputEncoding = Encoding.UTF8;

// Nơi duy nhất khởi tạo các lớp cụ thể (composition root)
IAppLogger logger = new FileLogger("club-log.txt");
IClubRepository clubs = new LoggingClubRepository(new InMemoryClubRepository(), logger);
IMemberRepository members = new InMemoryMemberRepository();
INotificationServiceFactory factory = new NotificationServiceFactory();

var clubService = new ClubService(clubs, members, factory, logger);
var eventService = new EventService(clubs,
[
    new EmailNotifier(members, factory.Create(NotificationChannel.Email)),
    new LogNotifier(logger)
]);
var reportService = new ReportService(clubs, members);

var club = clubService.CreateClub("Tech Club", "Câu lạc bộ công nghệ", "president@gmail.com");
clubService.AddMember(club.Id, "Nguyễn Văn A", "a@student.dthu.edu.vn");
eventService.CreateEvent(club.Id, "Workshop SOLID", new DateTime(2027, 1, 20));

Console.WriteLine(reportService.Generate(new ConsoleReportStrategy()));
Console.WriteLine(reportService.Generate(new CsvReportStrategy()));
