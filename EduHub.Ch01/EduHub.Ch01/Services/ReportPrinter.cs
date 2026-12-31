using EduHub.Ch01.Domain;

namespace EduHub.Ch01.Services;

public class ReportPrinter
{
    public void Print(Club club, Event ev, List<Registration> registrations, List<CheckIn> checkIns)
    {
        Console.WriteLine("\n========================================");
        Console.WriteLine("               FINAL REPORT");
        Console.WriteLine("========================================");

        Console.WriteLine("Club: " + club.Name);
        Console.WriteLine("Total members: " + club.MemberCount());
        Console.WriteLine("Event: " + ev.Title);
        Console.WriteLine("Total registrations: " + registrations.Count);
        Console.WriteLine("Confirmed registrations: " +
            registrations.Count(r => r.Status == Registration.ConfirmedStatus));
        Console.WriteLine("Total check-ins: " + checkIns.Count);

        Console.WriteLine("\nRegistered members:");
        foreach (Registration registration in registrations)
        {
            Member member = club.Members.First(m => m.Id == registration.MemberId);
            Console.WriteLine("- " + member.Name);
        }

        Console.WriteLine("\nChecked-in members:");
        foreach (CheckIn checkIn in checkIns)
        {
            Registration registration = registrations.First(r => r.Id == checkIn.RegistrationId);
            Member member = club.Members.First(m => m.Id == registration.MemberId);
            Console.WriteLine("- " + member.Name);
        }
    }
}
