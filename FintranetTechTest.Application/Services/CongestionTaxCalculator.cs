using FintranetTechTest.Application.DTOs;
using FintranetTechTest.Application.Helpers;
using FintranetTechTest.Application.Interfaces;
using FintranetTechTest.Domain.Entities;

namespace FintranetTechTest.Application.Services;
public class CongestionTaxCalculator : ICongestionTaxCalculator
{
    private readonly ITaxRuleRepository _taxResultRepository;
    public CongestionTaxCalculator(ITaxRuleRepository taxResultRepository)
    {
        _taxResultRepository = taxResultRepository;
    }
    public TaxResultDto GetTax(TaxRequestDto request)
    {
        var brackets = _taxResultRepository.GetTimeBrackets(request.City);
        var exempt = _taxResultRepository.GetExemptVehicles(request.City);
        int maxDaily = _taxResultRepository.GetDailyMaximum(request.City);
        int interval = _taxResultRepository.GetSingleChargIntervalMinutes(request.City);


        if (exempt.Contains(request.VehicleType))
            return new TaxResultDto(0);

        var grouped = request.Dates.GroupBy(d => d.Date);
        int total = 0;

        foreach (var day in grouped)
        {
            var date = day.Key;

            if(date.Year != 2013) continue;
            if (DateHelper.IsWeekwnd(date)) continue;
            if (date.Month == 7) continue;
            if(_taxResultRepository.IsHoliday(date, request.City)) continue;
            if(_taxResultRepository.IsDayBeforeHoliday(date, request.City)) continue;


            int dailyFee = CalculateDay(day.ToList(), brackets, interval);
            total += Math.Min(dailyFee, maxDaily);
        }

        return new TaxResultDto(total);
    }

    private int CalculateDay(List<DateTime> stamps, List<TimeBracket> brackets, int interval)
    {
        stamps.Sort();

        int total = 0;
        DateTime start = stamps.First();
        int maxFee = GetFee(start, brackets);

        foreach (var stamp in stamps)
        {
            int fee = GetFee(stamp, brackets);

            if ((stamp - start).TotalMinutes <= interval)
            {
                if (fee > maxFee) maxFee = fee;
            }
            else
            {
                total += maxFee;
                start = stamp;
                maxFee = fee;
            }
        }

        return total + maxFee;
    }


    private int GetFee(DateTime time, List<TimeBracket> brackets)
    {
        var t = time.TimeOfDay;
        var bracket = brackets.FirstOrDefault(b => t >= b.Start && t <= b.End);
        return bracket?.Fee ?? 0;
    }
}


