using MediatR;

namespace SalonSaaS.Application.Features.Employees.Commands.ResetWorkingSchedule;

public sealed record ResetEmployeeWorkingScheduleCommand(Guid EmployeeId) : IRequest;