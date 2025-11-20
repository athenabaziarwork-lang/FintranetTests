using FintranetTechTest.Infrastructure.Persistence.ConfigModel;
using Microsoft.EntityFrameworkCore;

namespace FintranetTechTest.Infrastructure.Persistence;

public class AppDbContext : DbContext
{

    public DbSet<TimeBracketEntity> TimeBrackets { get; set; }
    public DbSet<HolidayEntity> Holidays { get; set; }
    public DbSet<VehicleExemptionEntity> Exemptions { get; set; }
    public DbSet<CityTaxRuleEntity> CityTaxRule { get; set; }

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}
