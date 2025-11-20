using FintranetTechTest.Application.DTOs;
using FintranetTechTest.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FintranetTechTest.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CongestionTaxController : ControllerBase
{
    private readonly ICongestionTaxCalculator _congestionTaxCalculator;

    public CongestionTaxController(ICongestionTaxCalculator congestionTaxCalculator)
    {
        _congestionTaxCalculator = congestionTaxCalculator;
    }

    [HttpPost]
    public IActionResult Calculate([FromBody] TaxRequestDto dto)
    {
        var result = _congestionTaxCalculator.GetTax(dto);
        return Ok(result);
    }
}
