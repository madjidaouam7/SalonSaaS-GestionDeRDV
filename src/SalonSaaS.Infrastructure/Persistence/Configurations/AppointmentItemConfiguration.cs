
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Infrastructure.Persistence.Configurations;

public class AppointmentItemConfiguration : IEntityTypeConfiguration<AppointmentItem>
{
    public void Configure(EntityTypeBuilder<AppointmentItem> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ServiceName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.ServicePrice)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(x => x.ServiceDurationMinutes)
            .IsRequired();

        builder.HasOne<Appointment>()
            .WithMany(x => x.Items)
            .HasForeignKey(x => new { x.SalonId, x.AppointmentId })
            .HasPrincipalKey(x => new { x.SalonId, x.Id })
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne<Service>()
            .WithMany()
            .HasForeignKey(x => new { x.SalonId, x.ServiceId })
            .HasPrincipalKey(x => new { x.SalonId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new
        {
            x.SalonId,
            x.AppointmentId,
            x.ServiceId
        }).IsUnique();
    }
}
