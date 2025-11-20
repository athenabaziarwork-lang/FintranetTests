namespace FintranetTechTest.Application.DTOs;
public class TaxRequestDto
{
    public string VehicleType {  get; set; }
    public List<DateTime> Dates { get; set; }
    public string City { get; set; }
}

