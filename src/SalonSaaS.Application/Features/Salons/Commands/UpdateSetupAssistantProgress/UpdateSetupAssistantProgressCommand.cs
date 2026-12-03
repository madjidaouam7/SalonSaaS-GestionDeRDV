using MediatR;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Application.Features.Salons.Commands.UpdateSetupAssistantProgress;

public enum SetupAssistantProgressAction
{
    Start = 1,
    ChangeStep = 2,
    Defer = 3,
    Resume = 4,
    Complete = 5
}

public sealed record UpdateSetupAssistantProgressCommand(
    SetupAssistantProgressAction Action,
    SetupAssistantStep? Step
) : IRequest;
