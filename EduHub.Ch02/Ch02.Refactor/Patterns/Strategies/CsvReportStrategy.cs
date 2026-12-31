namespace EduHub.Ch02.Patterns.Strategies;

public class CsvReportStrategy : IReportStrategy
{
    public string Generate(IReadOnlyList<ClubStat> stats) =>
        "Club,Members\n" + string.Join("\n", stats.Select(s => $"{Escape(s.ClubName)},{s.MemberCount}"));

    private static string Escape(string value) => $"\"{value.Replace("\"", "\"\"")}\"";
}
