using FintranetTechTest.Domain.Entities;

namespace FintranetTechTest.Application.Interfaces;
public interface ITaxRuleRepository
{
    List<TimeBracket> GetTimeBrackets(string city);
    List<string> GetExemptVehicles(string city);
    int GetDailyMaximum(string city);
    int GetSingleChargIntervalMinutes(string city);
    bool IsHoliday(DateTime date,string city);
    bool IsDayBeforeHoliday(DateTime date, string city);
}
