using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Infrastructure.Persistence.Configurations;

public class EmployeeDayOffConfiguration : IEntityTypeConfiguration<EmployeeDayOff>
{
    public void Configure(EntityTypeBuilder<EmployeeDayOff> builder)
    {
        builder.HasKey(x => new { x.SalonId, x.EmployeeId, x.DayOfWeek });

        builder.Property(x => x.DayOfWeek)
            .IsRequired();

        builder.HasIndex(x => new { x.SalonId, x.EmployeeId });
    }
}
