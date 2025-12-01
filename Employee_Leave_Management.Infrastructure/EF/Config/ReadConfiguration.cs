using Employee_Leave_Management.Infrastructure.EF.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Employee_Leave_Management.Infrastructure.EF.Config;

    internal sealed class ReadConfiguration : IEntityTypeConfiguration<EmployeeEntityReadModel>
    {
        public void Configure(EntityTypeBuilder<EmployeeEntityReadModel> builder)
        {
            builder.ToTable("Employee");
            builder.HasKey(pl => pl.EmpId);

            //builder
            //    .Property(pl => pl.FirstName)
            //    .HasConversion(l => l.ToString(), l => EmployeeName.Create(l));

            //builder
            //    .HasMany(pl => pl.Items)
            //    .WithOne(pi => pi.Employee);
        }

   // public void Configure(EntityTypeBuilder<EmployeeEntityReadModel> builder) => builder.ToTable("EmployeeItems");
}
