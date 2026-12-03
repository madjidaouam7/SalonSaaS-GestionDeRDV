
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Infrastructure.Identity;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Infrastructure.Persistence.Configurations;

public class SalonConfiguration : IEntityTypeConfiguration<Salon>
{
    public void Configure(EntityTypeBuilder<Salon> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.Name)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(s => s.Slug)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasDefaultValue(SalonStatus.Active);

        builder.Property(x => x.SetupAssistantStatus)
            .IsRequired()
            .HasDefaultValue(SetupAssistantStatus.NotStarted);

        builder.Property(x => x.CurrentSetupStep)
            .IsRequired(false);

        builder.Property(x => x.SetupCompletedAt)
            .IsRequired(false);

        builder.Property(x => x.IsSetupDeferred)
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasIndex(s => s.Slug)
            .IsUnique();

        builder.HasIndex(s => s.OwnerId)
            .IsUnique();

        builder.HasOne<ApplicationUser>()
            .WithOne(u => u.Salon)
            .HasForeignKey<Salon>(s => s.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
