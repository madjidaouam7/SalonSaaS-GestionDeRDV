using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SalonSaaS.Infrastructure.Identity;
using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Infrastructure.Persistence;

public class SalonSaaSDbContext : IdentityDbContext<ApplicationUser>
{
    public SalonSaaSDbContext(DbContextOptions<SalonSaaSDbContext> options) : base(options)
    {
    }

    public DbSet<Salon> Salons => Set<Salon>();
    public DbSet<SalonWorkingPeriod> SalonWorkingPeriods => Set<SalonWorkingPeriod>();
    public DbSet<SalonClosure> SalonClosures => Set<SalonClosure>();

    public DbSet<ServiceCategory> ServiceCategories => Set<ServiceCategory>();
    public DbSet<Service> Services => Set<Service>();

    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<EmployeeDayOff> EmployeeDaysOff => Set<EmployeeDayOff>();
    public DbSet<EmployeeService> EmployeeServices => Set<EmployeeService>();
    public DbSet<EmployeeWorkingPeriod> EmployeeWorkingPeriods => Set<EmployeeWorkingPeriod>();
    public DbSet<EmployeeTimeOff> EmployeeTimeOffs => Set<EmployeeTimeOff>();

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<AppointmentItem> AppointmentItems => Set<AppointmentItem>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<EmailNotification> EmailNotifications => Set<EmailNotification>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfigurationsFromAssembly(
            typeof(SalonSaaSDbContext).Assembly);

    }
}
