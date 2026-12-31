namespace SalonSaaS.Application.Common.Models;

public sealed record SalonStatisticsSummary(
    decimal Revenue,
    decimal PreviousPeriodRevenue,
    int FinancialCompletedAppointments,
    int CompletedAppointments,
    int CancelledAppointments,
    int NoShowAppointments,
    int UpcomingAppointments
);