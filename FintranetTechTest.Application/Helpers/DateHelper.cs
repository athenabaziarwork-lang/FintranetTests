namespace FintranetTechTest.Application.Helpers;
public static class DateHelper
{
    public static bool IsWeekwnd(DateTime date) =>
        date.DayOfWeek is DayOfWeek.Saturday or  DayOfWeek.Sunday;
}

