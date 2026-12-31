using EduHub.Ch02.Domain;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

public class ClubService(
    IClubRepository clubs,
    IMemberRepository members,
    INotificationServiceFactory factory,
    IAppLogger logger)
{
    public Club CreateClub(string name, string description, string presidentEmail)
    {
        var club = Club.Create(name, description);
        clubs.Add(club);
        factory.Create(NotificationChannel.Email).Send(presidentEmail, $"Club '{club.Name}' created");
        return club;
    }

    public Member AddMember(Guid clubId, string memberName, string email)
    {
        var club = clubs.GetById(clubId)
            ?? throw new InvalidOperationException("Club not found");

        if (!club.HasRoom(members.GetByClub(clubId).Count))
            throw new InvalidOperationException($"Club is full (max {Club.MaxMembers} members)");

        var member = new Member { Id = Guid.NewGuid(), Name = memberName, Email = email, ClubId = clubId };
        members.Add(member);
        logger.Log($"Member {memberName} joined {club.Name}");

        factory.Create(NotificationChannel.Email).Send(email, $"Welcome to {club.Name}");
        factory.Create(NotificationChannel.Slack).Send(club.Name, $"{memberName} joined");
        return member;
    }
}
