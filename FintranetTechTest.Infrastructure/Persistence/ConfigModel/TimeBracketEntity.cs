namespace FintranetTechTest.Infrastructure.Persistence.ConfigModel;

public class TimeBracketEntity
{
    public int Id { get; set; }
    public TimeSpan Start { get; set; }
    public TimeSpan End { get; set; }
    public int Fee { get; set; }
}
