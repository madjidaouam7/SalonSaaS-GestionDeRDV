namespace SalonSaaS.Api.DTOs.Employees;

public sealed record SetEmployeeDayOffRequestDto(
    DayOfWeek DayOfWeek,
    bool IsDayOff
);
