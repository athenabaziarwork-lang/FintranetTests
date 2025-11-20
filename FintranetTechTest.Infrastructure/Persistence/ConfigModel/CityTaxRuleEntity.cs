namespace FintranetTechTest.Infrastructure.Persistence.ConfigModel;

public class CityTaxRuleEntity
{
    public int Id { get; set; }
    public string City { get; set; }
    public int DailyMaximum { get; set; }
    public int SingleChargeInterval { get; set; }

}
