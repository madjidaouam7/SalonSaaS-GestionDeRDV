using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Infrastructure.Persistence.Configurations;

public class EmployeeWorkingPeriodConfiguration : IEntityTypeConfiguration<EmployeeWorkingPeriod>
{
    public void Configure(EntityTypeBuilder<EmployeeWorkingPeriod> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.DayOfWeek)
            .IsRequired();

        builder.Property(x => x.StartTime)
            .IsRequired();

        builder.Property(x => x.EndTime)
            .IsRequired();

        builder.HasOne<Employee>()
            .WithMany()
            .HasForeignKey(x => new { x.SalonId, x.EmployeeId })
            .HasPrincipalKey(x => new { x.SalonId, x.Id })
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.SalonId, x.EmployeeId, x.DayOfWeek });
    }
}