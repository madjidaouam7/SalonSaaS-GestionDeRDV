namespace SalonSaaS.Api.DTOs.EmployeeTimeOffs;

public sealed record UpdateEmployeeTimeOffRequestDto(
    DateTime StartDateTime,
    DateTime EndDateTime,
    string? Reason
);
