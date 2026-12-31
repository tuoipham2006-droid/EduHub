using EduHub.Ch02.Domain;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

public class EventService(IClubRepository clubs, IEnumerable<IEventObserver> observers)
{
    public Event CreateEvent(Guid clubId, string title, DateTime date)
    {
        var club = clubs.GetById(clubId)
            ?? throw new InvalidOperationException("Club not found");

        var createdEvent = new Event { Id = Guid.NewGuid(), ClubId = clubId, Title = title, Date = date };

        foreach (var observer in observers)
            observer.OnEventCreated(club, createdEvent);

        return createdEvent;
    }
}
