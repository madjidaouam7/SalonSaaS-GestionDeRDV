using MediatR;

namespace SalonSaaS.Application.Features.EmployeeTimeOffs.Queries.GetEmployeeTimeOffs;

public sealed record GetEmployeeTimeOffsQuery(Guid EmployeeId) : IRequest<IReadOnlyCollection<EmployeeTimeOffResponse>>;

public sealed record EmployeeTimeOffResponse(
    Guid Id,
    Guid EmployeeId,
    DateTime StartDateTime,
    DateTime EndDateTime,
    string? Reason,
    DateTime CreatedAt
);
