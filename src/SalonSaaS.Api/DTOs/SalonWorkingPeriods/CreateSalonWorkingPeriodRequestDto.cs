namespace SalonSaaS.Api.DTOs.SalonWorkingPeriods;

public record CreateSalonWorkingPeriodRequestDto(
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime);