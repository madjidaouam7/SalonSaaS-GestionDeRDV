namespace SalonSaaS.Api.DTOs.EmployeeWorkingPeriods;

public record UpdateEmployeeWorkingPeriodRequestDto(
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime);