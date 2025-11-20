using FintranetTechTest.Application.DTOs;

namespace FintranetTechTest.Application.Interfaces;
public interface ICongestionTaxCalculator
{
    TaxResultDto GetTax(TaxRequestDto request);
}

