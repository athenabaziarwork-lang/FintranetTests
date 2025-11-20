namespace FintranetTechTest.Domain.Entities;

public class TimeBracket
{
    public int Id { get; set; }
    public string City { get; set; }
    public TimeSpan Start { get; set; }
    public TimeSpan End { get; set; }
    public int Fee { get; set; }
}

