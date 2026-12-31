using EduHub.Ch02.Domain;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Patterns.Observers;

public class EmailNotifier(IMemberRepository members, INotificationService email) : IEventObserver
{
    public void OnEventCreated(Club club, Event createdEvent)
    {
        foreach (var member in members.GetByClub(club.Id))
            email.Send(member.Email, $"new event '{createdEvent.Title}' at {club.Name}");
    }
}
