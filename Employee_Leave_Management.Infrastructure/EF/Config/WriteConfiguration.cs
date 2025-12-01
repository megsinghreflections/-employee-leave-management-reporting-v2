using Employee_Leave_Management.Domain.Entities;
using Employee_Leave_Management.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Employee_Leave_Management.Infrastructure.EF.Config;

internal sealed class WriteConfiguration : IEntityTypeConfiguration<EmployeeEntity>, IEntityTypeConfiguration<EmployeeEntities>
{
    public void Configure(EntityTypeBuilder<EmployeeEntity> builder)
    {
        builder.HasKey(pl => pl.Id);

        builder.HasMany(typeof(EmployeeEntities), "_items");

        builder.ToTable("SampleEntity");
    }

    public void Configure(EntityTypeBuilder<EmployeeEntities> builder)
    {
        builder.Property<Guid>("Id");
        builder.Property(pi => pi.FirstName);
        builder.Property(pi => pi.LastName);
        //builder.Property(pi => pi.Title);
        builder.ToTable("SampleEntityItems");
    }
}
