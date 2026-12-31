using MediatR;
using SalonSaaS.Application.Common.Models;

namespace SalonSaaS.Application.Features.Statistics.Queries.GetSalonStatistics;

public sealed record GetSalonStatisticsQuery(
    StatisticsPeriod Period,
    DateTime? CustomStartDate,
    DateTime? CustomEndDate
) : IRequest<GetSalonStatisticsQueryResponse>;

public enum StatisticsPeriod
{
    Today = 1,
    ThisWeek = 2,
    ThisMonth = 3,
    ThisYear = 4,
    Custom = 5
}

public sealed record GetSalonStatisticsQueryResponse(
    DateTime StartDate,
    DateTime EndDate,
    decimal Revenue,
    decimal PreviousPeriodRevenue,
    decimal? RevenueChangePercentage,
    decimal AverageTicket,
    int FinancialCompletedAppointments,
    int CompletedAppointments,
    int CancelledAppointments,
    int NoShowAppointments,
    int UpcomingAppointments,
    decimal RealizationRate,
    IReadOnlyList<SalonStatisticsRevenuePoint> RevenuePoints
);
