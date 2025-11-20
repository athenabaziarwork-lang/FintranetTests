using FintranetTechTest.Application.Services;
using FintranetTechTest.Application.DTOs;
using Moq;
using Xunit;
using FintranetTechTest.Application.Interfaces;
using FintranetTechTest.Tests;

public class CongestionTaxCalculatorTests
{
    private readonly Mock<ITaxRuleRepository> _repo;
    private readonly CongestionTaxCalculator _calculator;

    public CongestionTaxCalculatorTests()
    {
        _repo = new Mock<ITaxRuleRepository>();

        _repo.Setup(r => r.GetDailyMaximum("Gothenburg")).Returns(60);
        _repo.Setup(r => r.GetSingleChargIntervalMinutes("Gothenburg")).Returns(60);

        _repo.Setup(r => r.GetExemptVehicles("Gothenburg"))
             .Returns(new List<string> { "Motorcycle" });

        _repo.Setup(r => r.GetTimeBrackets("Gothenburg"))
            .Returns(TimeBracketTestData.DefaultBrackets());

        _calculator = new CongestionTaxCalculator(_repo.Object);
    }

    [Fact]
    public void ExemptVehicle_ShouldReturnZero()
    {
        var request = new TaxRequestDto
        {
            VehicleType = "Motorcycle",
            Dates = new List<DateTime> { new(2013, 2, 8, 7, 30, 0) }
        };

        var result = _calculator.GetTax(request);

        Assert.Equal(0, result.TotalFee);
    }

    [Fact]
    public void Holiday_ShouldReturnZero()
    {
        _repo.Setup(r => r.IsHoliday(It.IsAny<DateTime>(), "Gothenburg")).Returns(true);
        _repo.Setup(r => r.IsDayBeforeHoliday(It.IsAny<DateTime>(), "Gothenburg")).Returns(false);

        var request = new TaxRequestDto
        {
            VehicleType = "Car",
            Dates = new List<DateTime> { new(2013, 1, 1, 8, 0, 0) }
        };

        var result = _calculator.GetTax(request);

        Assert.Equal(0, result.TotalFee);
    }

    [Fact]
    public void SingleChargeRule_AppliesCorrectly()
    {
        _repo.Setup(r => r.IsHoliday(It.IsAny<DateTime>(), "Gothenburg")).Returns(false);
        _repo.Setup(r => r.IsDayBeforeHoliday(It.IsAny<DateTime>(), "Gothenburg")).Returns(false);

        var request = new TaxRequestDto
        {
            VehicleType = "Car",
            Dates = new List<DateTime>
            {
                new(2013, 2, 8, 7, 00, 0),   // 18 SEK
                new(2013, 2, 8, 7, 30, 0)    // within 60 minutes, fee 18
            }
        };

        var result = _calculator.GetTax(request);

        Assert.Equal(18, result.TotalFee);
    }
}