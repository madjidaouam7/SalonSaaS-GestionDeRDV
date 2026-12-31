
using Microsoft.EntityFrameworkCore;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Application.Common.Models;
using SalonSaaS.Domain.Enums;
using SalonSaaS.Infrastructure.Persistence;

namespace SalonSaaS.Infrastructure.Repositories;

public class SalonStatisticsRepository : ISalonStatisticsRepository
{
    private readonly SalonSaaSDbContext _dbContext;

    public SalonStatisticsRepository(SalonSaaSDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<SalonStatisticsSummary> GetSummaryAsync(
        Guid salonId,
        DateTime startAtUtc,
        DateTime endAtUtc,
        DateTime previousStartAtUtc,
        DateTime previousEndAtUtc,
        DateTime nowUtc,
        CancellationToken cancellationToken)
    {
        var currentCompletedAppointments = _dbContext.Appointments
            .AsNoTracking()
            .Where(x =>
                x.SalonId == salonId &&
                x.Status == AppointmentStatus.Completed &&
                x.CompletedAt >= startAtUtc &&
                x.CompletedAt < endAtUtc);

        var revenue = await currentCompletedAppointments
            .SelectMany(x => x.Items)
            .SumAsync(x => (decimal?)x.ServicePrice, cancellationToken) ?? 0m;

        var financialCompletedAppointments =
            await currentCompletedAppointments.CountAsync(cancellationToken);

        var previousCompletedAppointments = _dbContext.Appointments
            .AsNoTracking()
            .Where(x =>
                x.SalonId == salonId &&
                x.Status == AppointmentStatus.Completed &&
                x.CompletedAt >= previousStartAtUtc &&
                x.CompletedAt < previousEndAtUtc);

        var previousPeriodRevenue = await previousCompletedAppointments
            .SelectMany(x => x.Items)
            .SumAsync(x => (decimal?)x.ServicePrice, cancellationToken) ?? 0m;

        var activityAppointments = _dbContext.Appointments
            .AsNoTracking()
            .Where(x =>
                x.SalonId == salonId &&
                x.StartAt >= startAtUtc &&
                x.StartAt < endAtUtc);

        var completedAppointments = await activityAppointments
            .CountAsync(
                x => x.Status == AppointmentStatus.Completed,
                cancellationToken);

        var cancelledAppointments = await activityAppointments
            .CountAsync(
                x => x.Status == AppointmentStatus.Cancelled,
                cancellationToken);

        var noShowAppointments = await activityAppointments
            .CountAsync(
                x => x.Status == AppointmentStatus.NoShow,
                cancellationToken);

        var upcomingAppointments = await activityAppointments
            .CountAsync(
                x => x.Status == AppointmentStatus.Confirmed &&
                     x.StartAt >= nowUtc,
                cancellationToken);

        return new SalonStatisticsSummary(
            revenue,
            previousPeriodRevenue,
            financialCompletedAppointments,
            completedAppointments,
            cancelledAppointments,
            noShowAppointments,
            upcomingAppointments);
    }


    public async Task<IReadOnlyList<SalonStatisticsRevenueEntry>> GetRevenueEntriesAsync(
    Guid salonId,
    DateTime startAtUtc,
    DateTime endAtUtc,
    CancellationToken cancellationToken)
    {
        var entries = await _dbContext.Appointments
            .AsNoTracking()
            .Where(x =>
                x.SalonId == salonId &&
                x.Status == AppointmentStatus.Completed &&
                x.CompletedAt.HasValue &&
                x.CompletedAt.Value >= startAtUtc &&
                x.CompletedAt.Value < endAtUtc)
            .Select(x => new SalonStatisticsRevenueEntry(
                x.CompletedAt!.Value,
                x.Items.Sum(item => item.ServicePrice)))
            .ToListAsync(cancellationToken);

        return entries;
    }
}
