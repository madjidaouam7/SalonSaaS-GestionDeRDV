using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using SalonSaaS.Application.Common.Behaviors;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Application.Services;

namespace SalonSaaS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(assembly);

            configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });

        services.AddValidatorsFromAssembly(assembly);

        services.AddScoped<IEmployeeWorkingScheduleSynchronizer, EmployeeWorkingScheduleSynchronizer>();

        return services;
    }
}
