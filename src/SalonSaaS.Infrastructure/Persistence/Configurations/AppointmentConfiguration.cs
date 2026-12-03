
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Infrastructure.Persistence.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.EmployeeName)
            .IsRequired()
            .HasMaxLength(301);

        builder.Property(x => x.CustomerName)
            .IsRequired()
            .HasMaxLength(301);

        builder.Property(x => x.CustomerPhoneNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(x => x.CustomerEmail)
            .HasMaxLength(254);

        builder.Property(x => x.StartAt)
            .IsRequired();

        builder.Property(x => x.EndAt)
            .IsRequired();

        builder.Property(x => x.Status)
            .IsRequired()
            .HasDefaultValue(AppointmentStatus.Confirmed);

        builder.Property(x => x.InternalNote)
            .HasMaxLength(1000);

        builder.Property(x => x.CancellationReason)
            .HasMaxLength(300);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasAlternateKey(x => new { x.SalonId, x.Id });

        builder.HasOne<Customer>()
            .WithMany()
            .HasForeignKey(x => new { x.SalonId, x.CustomerId })
            .HasPrincipalKey(x => new { x.SalonId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Employee>()
            .WithMany()
            .HasForeignKey(x => new { x.SalonId, x.EmployeeId })
            .HasPrincipalKey(x => new { x.SalonId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.SalonId, x.StartAt });

        builder.HasIndex(x => new { x.SalonId, x.EmployeeId, x.StartAt });

        builder.HasIndex(x => new { x.SalonId, x.CustomerId });
    }
}
