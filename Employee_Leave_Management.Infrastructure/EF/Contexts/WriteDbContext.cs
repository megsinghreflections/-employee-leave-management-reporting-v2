using Employee_Leave_Management.Domain.Entities;
using Employee_Leave_Management.Domain.ValueObjects;
using Employee_Leave_Management.Infrastructure.EF.Config;
using Microsoft.EntityFrameworkCore;

namespace Employee_Leave_Management.Infrastructure.EF.Contexts;

internal sealed class WriteDbContext : DbContext
{
    public DbSet<EmployeeEntity> SampleEntities { get; set; }



    public WriteDbContext(DbContextOptions<WriteDbContext> options) : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("SampleEntity");

        var configuration = new WriteConfiguration();
        modelBuilder.ApplyConfiguration<EmployeeEntity>(configuration);
        modelBuilder.ApplyConfiguration<EmployeeEntities>(configuration);
    }
}
