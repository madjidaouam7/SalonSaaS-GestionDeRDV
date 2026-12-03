namespace SalonSaaS.Api.DTOs.SalonWorkingPeriods;

public record UpdateSalonWorkingPeriodRequestDto(
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime);