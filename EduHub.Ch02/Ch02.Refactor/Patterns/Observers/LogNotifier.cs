using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;

namespace EduHub.Ch02.Patterns.Observers;

public class LogNotifier(IAppLogger logger) : IEventObserver
{
    public void OnEventCreated(Club club, Event createdEvent) =>
        logger.Log($"Event created: {createdEvent.Title}");
}
