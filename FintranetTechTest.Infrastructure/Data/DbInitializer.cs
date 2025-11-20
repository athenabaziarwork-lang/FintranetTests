using FintranetTechTest.Infrastructure.Persistence;
using FintranetTechTest.Infrastructure.Persistence.ConfigModel;

namespace FintranetTechTest.Infrastructure.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext context)
    {
        if (!context.Holidays.Any())
        {
            context.Holidays.AddRange(new List<HolidayEntity>
            {
                new() { Date = new DateTime(2013, 1, 1) },
                new() { Date = new DateTime(2013, 3, 29) },
                new() { Date = new DateTime(2013, 4, 1) },
                new() { Date = new DateTime(2013, 5, 1) },
                new() { Date = new DateTime(2013, 5, 9) },
                new() { Date = new DateTime(2013, 6, 6) },
                new() { Date = new DateTime(2013, 6, 21) },
                new() { Date = new DateTime(2013, 12, 24) },
                new() { Date = new DateTime(2013, 12, 25) },
                new() { Date = new DateTime(2013, 12, 26) },
                new() { Date = new DateTime(2013, 12, 31) },
            });
        }

        context.SaveChanges();
    }
}

