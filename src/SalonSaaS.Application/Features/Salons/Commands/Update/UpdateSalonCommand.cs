using MediatR;

namespace SalonSaaS.Application.Features.Salons.Commands.Update;

public sealed record UpdateSalonCommand(
    string Name,
    string? PhoneNumber,
    string? Email,
    string? Address,
    string? Description
) : IRequest;