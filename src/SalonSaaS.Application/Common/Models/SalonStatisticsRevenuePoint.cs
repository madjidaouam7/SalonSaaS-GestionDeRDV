namespace SalonSaaS.Application.Common.Models;

public sealed record SalonStatisticsRevenuePoint(
    DateTime Date,
    decimal Revenue
);