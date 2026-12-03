namespace SalonSaaS.Api.DTOs.EmployeeTimeOffs;

public sealed record CreateEmployeeTimeOffRequestDto(
    DateTime StartDateTime,
    DateTime EndDateTime,
    string? Reason
);
