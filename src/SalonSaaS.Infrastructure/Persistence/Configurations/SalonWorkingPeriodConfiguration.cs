using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Infrastructure.Persistence.Configurations;

public class SalonWorkingPeriodConfiguration : IEntityTypeConfiguration<SalonWorkingPeriod>
{
    public void Configure(EntityTypeBuilder<SalonWorkingPeriod> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.DayOfWeek)
            .IsRequired();

        builder.Property(x => x.StartTime)
            .IsRequired();

        builder.Property(x => x.EndTime)
            .IsRequired();

        builder.HasOne<Salon>()
            .WithMany()
            .HasForeignKey(x => x.SalonId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.SalonId, x.DayOfWeek });
    }
}