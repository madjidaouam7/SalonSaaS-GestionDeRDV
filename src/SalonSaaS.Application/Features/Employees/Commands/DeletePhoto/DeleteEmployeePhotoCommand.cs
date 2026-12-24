using MediatR;

namespace SalonSaaS.Application.Features.Employees.Commands.DeletePhoto;

public sealed record DeleteEmployeePhotoCommand(Guid EmployeeId) : IRequest;
