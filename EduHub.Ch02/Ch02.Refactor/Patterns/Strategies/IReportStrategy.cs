namespace EduHub.Ch02.Patterns.Strategies;

public interface IReportStrategy
{
    string Generate(IReadOnlyList<ClubStat> stats);
}
