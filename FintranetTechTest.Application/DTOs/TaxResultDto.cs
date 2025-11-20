namespace FintranetTechTest.Application.DTOs;
public class TaxResultDto
{
    public int TotalFee { get; }

    public TaxResultDto(int totalFee)
    {
        TotalFee = totalFee;
    }
}

