
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Infrastructure.Persistence.Configurations;

public class EmailNotificationConfiguration : IEntityTypeConfiguration<EmailNotification>
{
    public void Configure(EntityTypeBuilder<EmailNotification> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Type)
            .IsRequired();

        builder.Property(x => x.RecipientEmail)
            .IsRequired()
            .HasMaxLength(254);

        builder.Property(x => x.Subject)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasDefaultValue(Domain.Enums.EmailNotificationStatus.Pending);

        builder.Property(x => x.ScheduledAt)
            .IsRequired();

        builder.Property(x => x.SentAt);

        builder.Property(x => x.ProcessingAt);

        builder.Property(x => x.AttemptCount)
            .IsRequired()
            .HasDefaultValue(0);

        builder.Property(x => x.LastError)
            .HasMaxLength(2000);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne<Appointment>()
            .WithMany()
            .HasForeignKey(x => new { x.SalonId, x.AppointmentId })
            .HasPrincipalKey(x => new { x.SalonId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.SalonId, x.AppointmentId });

        builder.HasIndex(x => new { x.Status, x.ScheduledAt });

        builder.HasIndex(x => new { x.SalonId, x.AppointmentId, x.Type, x.RecipientEmail })
            .IsUnique();
    }
}
