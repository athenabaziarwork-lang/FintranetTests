using FintranetTechTest.Application.Interfaces;
using FintranetTechTest.Domain.Entities;
using FintranetTechTest.Infrastructure.Persistence;

namespace FintranetTechTest.Infrastructure.Repositories;

public class TaxRuleRepository : ITaxRuleRepository
{
    private readonly AppDbContext _db;

    public TaxRuleRepository(AppDbContext db)
    {
        _db = db;
    }
    public int GetDailyMaximum(string city)
    {
        return _db.CityTaxRule
            .FirstOrDefault(s => s.City == city)?.DailyMaximum ?? 60;
    }

    public List<string> GetExemptVehicles(string city)
    {
        return _db.Exemptions
            .Where(e => e.City == city)
            .Select(e => e.VehicleType)            
            .ToList();
    }

    public int GetSingleChargIntervalMinutes(string city)
    {
        return _db.CityTaxRule
            .FirstOrDefault(s => s.City == city)?.SingleChargeInterval ?? 60; 
            
    }

    public List<TimeBracket> GetTimeBrackets(string city)
    {
        return _db.TimeBrackets
            .Select(t => new TimeBracket
            {
                Start = t.Start,
                End = t.End,
                Fee = t.Fee
            }).Where(t => t.City == city)
            .ToList();
    }

    public bool IsHoliday(DateTime date, string city)
    {
        return _db.Holidays.Any(h => h.Date == date.Date && h.City == city);
    }

    public bool IsDayBeforeHoliday(DateTime date, string city)
    {
        var next = date.AddDays(1);
        return _db.Holidays.Any(h => h.Date == next.Date && h.City == city);
    }

  
}
