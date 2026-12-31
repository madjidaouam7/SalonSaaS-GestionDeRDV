using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SalonSaaS.Infrastructure.Persistence;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Infrastructure.Security;
using SalonSaaS.Infrastructure.Identity;
using SalonSaaS.Infrastructure.Services;
using SalonSaaS.Infrastructure.Repositories;

namespace SalonSaaS.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<SalonSaaSDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddHttpContextAccessor();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IOwnerRegistrationService, OwnerRegistrationService>();
        services.AddScoped<IUserAuthenticationService, UserAuthenticationService>();
        services.AddScoped<IRefreshTokenService, RefreshTokenService>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ISalonContextService, SalonContextService>();
        services.AddScoped<IServiceCategoryRepository, ServiceCategoryRepository>();
        services.AddScoped<IServiceRepository, ServiceRepository>();
        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddSingleton<IEmployeePhotoStorage>(_ =>
            new LocalEmployeePhotoStorage(configuration["EmployeePhotos:StoragePath"]));
        services.AddScoped<IEmployeeServiceRepository, EmployeeServiceRepository>();
        services.AddScoped<ISalonWorkingPeriodRepository, SalonWorkingPeriodRepository>();
        services.AddScoped<ISalonClosureRepository, SalonClosureRepository>();
        services.AddScoped<IEmployeeWorkingPeriodRepository, EmployeeWorkingPeriodRepository>();
        services.AddScoped<IEmployeeTimeOffRepository, EmployeeTimeOffRepository>();
        services.AddScoped<ICustomerRepository, CustomerRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<ISalonRepository, SalonRepository>();
        services.AddScoped<IEmailNotificationRepository, EmailNotificationRepository>();
        services.AddScoped<IEmailSender, GmailEmailSender>();
        services.AddHostedService<EmailNotificationBackgroundService>();
        services.AddScoped<ISalonStatisticsRepository, SalonStatisticsRepository>();

        return services;
    }
}