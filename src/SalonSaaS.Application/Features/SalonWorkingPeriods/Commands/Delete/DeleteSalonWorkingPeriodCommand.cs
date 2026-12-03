using MediatR;

namespace SalonSaaS.Application.Features.SalonWorkingPeriods.Commands.Delete;

public record DeleteSalonWorkingPeriodCommand(Guid Id) : IRequest;