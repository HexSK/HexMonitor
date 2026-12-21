using Microsoft.EntityFrameworkCore;
using HexMonitor.Shared;

public class MonitorDbContext : DbContext
{
    public MonitorDbContext(
        DbContextOptions<MonitorDbContext> options
    ) : base(options) {}

    public DbSet<SystemMetrics> Metrics { get; set; }
}