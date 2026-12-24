using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Infrastructure.Persistence.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasAlternateKey(x => new { x.SalonId, x.Id });

        builder.Property(x => x.FirstName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(x => x.LastName)
            .HasMaxLength(150);

        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(20);

        builder.Property(x => x.Email)
            .HasMaxLength(254);

        builder.Property(x => x.PhotoUrl)
            .HasMaxLength(500);

        builder.Property(x => x.PhotoStorageKey)
            .HasMaxLength(100);

        builder.Property(x => x.Description)
            .HasMaxLength(1000);

        builder.Property(x => x.IsActive)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne<Salon>()
            .WithMany()
            .HasForeignKey(x => x.SalonId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(x => x.DaysOff)
            .WithOne()
            .HasForeignKey(x => new { x.SalonId, x.EmployeeId })
            .HasPrincipalKey(x => new { x.SalonId, x.Id })
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.SalonId, x.FirstName, x.LastName });
    }
}