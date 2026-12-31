using SalonSaaS.Application.Common.Models;

namespace SalonSaaS.Application.Common.Interfaces;

public interface ISalonStatisticsRepository
{
    Task<SalonStatisticsSummary> GetSummaryAsync(
        Guid salonId,
        DateTime startAtUtc,
        DateTime endAtUtc,
        DateTime previousStartAtUtc,
        DateTime previousEndAtUtc,
        DateTime nowUtc,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<SalonStatisticsRevenueEntry>> GetRevenueEntriesAsync(
        Guid salonId,
        DateTime startAtUtc,
        DateTime endAtUtc,
        CancellationToken cancellationToken);
}