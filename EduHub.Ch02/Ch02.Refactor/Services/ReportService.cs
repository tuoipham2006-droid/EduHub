using EduHub.Ch02.Patterns.Strategies;
using EduHub.Ch02.Repositories;

namespace EduHub.Ch02.Services;

public class ReportService(IClubRepository clubs, IMemberRepository members)
{
    public string Generate(IReportStrategy strategy)
    {
        var stats = clubs.GetAll()
            .Select(c => new ClubStat(c.Name, members.GetByClub(c.Id).Count))
            .ToList();

        return strategy.Generate(stats);
    }
}
