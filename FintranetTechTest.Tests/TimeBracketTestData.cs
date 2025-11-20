using FintranetTechTest.Domain.Entities;

namespace FintranetTechTest.Tests;

public static class TimeBracketTestData
{
    public static List<TimeBracket> DefaultBrackets() =>
        new()
        {
            new TimeBracket { Start = TimeSpan.Parse("06:00"), End = TimeSpan.Parse("06:29"), Fee = 8 },
            new TimeBracket { Start = TimeSpan.Parse("06:30"), End = TimeSpan.Parse("06:59"), Fee = 13 },
            new TimeBracket { Start = TimeSpan.Parse("07:00"), End = TimeSpan.Parse("07:59"), Fee = 18 },
            new TimeBracket { Start = TimeSpan.Parse("08:00"), End = TimeSpan.Parse("08:29"), Fee = 13 },
            new TimeBracket { Start = TimeSpan.Parse("08:30"), End = TimeSpan.Parse("14:59"), Fee = 8 },
            new TimeBracket { Start = TimeSpan.Parse("15:00"), End = TimeSpan.Parse("15:29"), Fee = 13 },
            new TimeBracket { Start = TimeSpan.Parse("15:30"), End = TimeSpan.Parse("16:59"), Fee = 18 },
            new TimeBracket { Start = TimeSpan.Parse("17:00"), End = TimeSpan.Parse("17:59"), Fee = 13 },
            new TimeBracket { Start = TimeSpan.Parse("18:00"), End = TimeSpan.Parse("18:29"), Fee = 8 },
        };
}