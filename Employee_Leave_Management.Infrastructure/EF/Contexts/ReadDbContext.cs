using Employee_Leave_Management.Infrastructure.EF.Config;
using Employee_Leave_Management.Infrastructure.EF.Models;
using Microsoft.EntityFrameworkCore;

namespace Employee_Leave_Management.Infrastructure.EF.Contexts;

internal sealed class ReadDbContext : DbContext
{
    public DbSet<EmployeeEntityReadModel> SampleEntities { get; set; }
    public DbSet<EmployeeEntityReadModel>? EmployeeEntities { get; internal set; }

    public ReadDbContext(DbContextOptions<ReadDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("SampleEntity");

        var configuration = new ReadConfiguration();
        modelBuilder.ApplyConfiguration<EmployeeEntityReadModel>(configuration);
        modelBuilder.ApplyConfiguration<EmployeeEntityReadModel>(configuration);
    }
}
