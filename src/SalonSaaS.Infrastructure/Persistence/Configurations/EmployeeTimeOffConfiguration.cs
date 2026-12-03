using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Infrastructure.Persistence.Configurations;

public class EmployeeTimeOffConfiguration : IEntityTypeConfiguration<EmployeeTimeOff>
{
    public void Configure(EntityTypeBuilder<EmployeeTimeOff> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.StartDateTime)
            .IsRequired();

        builder.Property(x => x.EndDateTime)
            .IsRequired();

        builder.Property(x => x.Reason)
            .HasMaxLength(300);

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.HasOne<Employee>()
            .WithMany()
            .HasForeignKey(x => new { x.SalonId, x.EmployeeId })
            .HasPrincipalKey(x => new { x.SalonId, x.Id })
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.SalonId, x.EmployeeId, x.StartDateTime });
    }
}