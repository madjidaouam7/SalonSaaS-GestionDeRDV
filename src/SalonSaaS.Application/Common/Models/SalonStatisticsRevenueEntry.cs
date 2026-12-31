namespace SalonSaaS.Application.Common.Models;

public sealed record SalonStatisticsRevenueEntry(
    DateTime CompletedAt,
    decimal Revenue
);