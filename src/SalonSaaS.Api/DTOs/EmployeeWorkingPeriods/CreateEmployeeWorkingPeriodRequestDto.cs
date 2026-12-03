namespace SalonSaaS.Api.DTOs.EmployeeWorkingPeriods;

public record CreateEmployeeWorkingPeriodRequestDto(
    DayOfWeek DayOfWeek,
    TimeOnly StartTime,
    TimeOnly EndTime);