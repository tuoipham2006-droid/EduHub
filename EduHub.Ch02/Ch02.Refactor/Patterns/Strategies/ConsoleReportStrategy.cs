namespace EduHub.Ch02.Patterns.Strategies;

public class ConsoleReportStrategy : IReportStrategy
{
    public string Generate(IReadOnlyList<ClubStat> stats) =>
        string.Join("\n", stats.Select(s => $"Club: {s.ClubName} | Members: {s.MemberCount}"));
}
