using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain;
using SalonSaaS.Application.Common.Models;

namespace SalonSaaS.Application.Features.Statistics.Queries.GetSalonStatistics;

public sealed class GetSalonStatisticsQueryHandler : IRequestHandler<GetSalonStatisticsQuery, GetSalonStatisticsQueryResponse>
{
    private readonly ISalonContextService _salonContextService;
    private readonly ISalonStatisticsRepository _statisticsRepository;

    public GetSalonStatisticsQueryHandler(ISalonContextService salonContextService, ISalonStatisticsRepository statisticsRepository)
    {
        _salonContextService = salonContextService;
        _statisticsRepository = statisticsRepository;
    }

    public async Task<GetSalonStatisticsQueryResponse> Handle(GetSalonStatisticsQuery request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContextService.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue)
            throw new NotFoundException("Aucun salon n'est associé à votre compte.");

        var today = SalonTimeZone.ToSalonTime(DateTime.UtcNow).Date;

        DateTime startDate;
        DateTime endDate;

        switch (request.Period)
        {
            case StatisticsPeriod.Today:
                startDate = today;
                endDate = today.AddDays(1);
                break;

            case StatisticsPeriod.ThisWeek:
                var daysSinceSunday = (int)today.DayOfWeek;
                startDate = today.AddDays(-daysSinceSunday);
                endDate = startDate.AddDays(7);
                break;

            case StatisticsPeriod.ThisMonth:
                startDate = new DateTime(today.Year, today.Month, 1);
                endDate = startDate.AddMonths(1);
                break;

            case StatisticsPeriod.ThisYear:
                startDate = new DateTime(today.Year, 1, 1);
                endDate = startDate.AddYears(1);
                break;

            case StatisticsPeriod.Custom:
                if (!request.CustomStartDate.HasValue || !request.CustomEndDate.HasValue)
                    throw new ConflictException("Les dates de début et de fin sont obligatoires pour une période personnalisée.");

                startDate = request.CustomStartDate.Value.Date;
                endDate = request.CustomEndDate.Value.Date.AddDays(1);

                if (startDate >= endDate)
                    throw new ConflictException("La date de début doit être antérieure ou égale à la date de fin.");

                if (endDate > today.AddDays(1))
                    throw new ConflictException("La période sélectionnée ne peut pas dépasser la date d'aujourd'hui.");
                break;

            default:
                throw new ConflictException("La période sélectionnée est invalide.");
        }

        var periodDuration = endDate - startDate;
        var previousEndDate = startDate;
        var previousStartDate = previousEndDate - periodDuration;

        var startAtUtc = SalonTimeZone.ToUtc(startDate);
        var endAtUtc = SalonTimeZone.ToUtc(endDate);
        var previousStartAtUtc = SalonTimeZone.ToUtc(previousStartDate);
        var previousEndAtUtc = SalonTimeZone.ToUtc(previousEndDate);
        var nowUtc = DateTime.UtcNow;

        var summary = await _statisticsRepository.GetSummaryAsync(
            salonId.Value,
            startAtUtc,
            endAtUtc,
            previousStartAtUtc,
            previousEndAtUtc,
            nowUtc,
            cancellationToken);

        var revenueEntries = await _statisticsRepository.GetRevenueEntriesAsync(
            salonId.Value,
            startAtUtc,
            endAtUtc,
            cancellationToken);

        var revenuePoints = BuildRevenuePoints(
            revenueEntries,
            request.Period,
            startDate,
            endDate);

        decimal? revenueChangePercentage = summary.PreviousPeriodRevenue == 0
            ? null
            : (summary.Revenue - summary.PreviousPeriodRevenue) / summary.PreviousPeriodRevenue * 100;

        var averageTicket = summary.FinancialCompletedAppointments == 0
            ? 0m
            : summary.Revenue / summary.FinancialCompletedAppointments;

        var realizationDenominator =
            summary.CompletedAppointments +
            summary.CancelledAppointments +
            summary.NoShowAppointments;

        var realizationRate = realizationDenominator == 0
            ? 0m
            : (decimal)summary.CompletedAppointments / realizationDenominator * 100;

        return new GetSalonStatisticsQueryResponse(
            startDate,
            endDate.AddDays(-1),
            summary.Revenue,
            summary.PreviousPeriodRevenue,
            revenueChangePercentage,
            averageTicket,
            summary.FinancialCompletedAppointments,
            summary.CompletedAppointments,
            summary.CancelledAppointments,
            summary.NoShowAppointments,
            summary.UpcomingAppointments,
            realizationRate,
            revenuePoints);
    }


    private static IReadOnlyList<SalonStatisticsRevenuePoint> BuildRevenuePoints(
    IReadOnlyList<SalonStatisticsRevenueEntry> entries,
    StatisticsPeriod period,
    DateTime startDate,
    DateTime endDate)
    {
        var useHourly = period == StatisticsPeriod.Today;

        var useMonthly = period == StatisticsPeriod.ThisYear ||
                         (period == StatisticsPeriod.Custom &&
                          (endDate - startDate).TotalDays > 31);

        var points = new List<SalonStatisticsRevenuePoint>();

        DateTime cursor;

        if (useHourly)
        {
            cursor = startDate;

            for (var hour = 0; hour < 24; hour++)
            {
                var bucket = cursor.AddHours(hour);

                points.Add(new SalonStatisticsRevenuePoint(
                    bucket,
                    GetRevenueForBucket(entries, bucket, bucket.AddHours(1), true)));
            }
        }
        else if (useMonthly)
        {
            cursor = new DateTime(startDate.Year, startDate.Month, 1);

            while (cursor < endDate)
            {
                var nextMonth = cursor.AddMonths(1);

                points.Add(new SalonStatisticsRevenuePoint(
                    cursor,
                    GetRevenueForBucket(entries, cursor, nextMonth, false)));

                cursor = nextMonth;
            }
        }
        else
        {
            cursor = startDate.Date;

            while (cursor < endDate)
            {
                var nextDay = cursor.AddDays(1);

                points.Add(new SalonStatisticsRevenuePoint(
                    cursor,
                    GetRevenueForBucket(entries, cursor, nextDay, false)));

                cursor = nextDay;
            }
        }

        return points;
    }

    private static decimal GetRevenueForBucket(
        IReadOnlyList<SalonStatisticsRevenueEntry> entries,
        DateTime bucketStart,
        DateTime bucketEnd,
        bool hourly)
    {
        return entries
            .Where(entry =>
            {
                var salonDate = SalonTimeZone.ToSalonTime(entry.CompletedAt);

                var entryBucket = hourly
                    ? salonDate.Date.AddHours(salonDate.Hour)
                    : salonDate.Date;

                var normalizedStart = hourly
                    ? bucketStart
                    : bucketStart.Date;

                var normalizedEnd = hourly
                    ? bucketEnd
                    : bucketEnd.Date;

                return entryBucket >= normalizedStart &&
                       entryBucket < normalizedEnd;
            })
            .Sum(entry => entry.Revenue);
    }
}
