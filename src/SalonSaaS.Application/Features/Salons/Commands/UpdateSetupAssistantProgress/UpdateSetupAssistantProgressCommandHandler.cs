using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Application.Features.Salons.Commands.UpdateSetupAssistantProgress;

public sealed class UpdateSetupAssistantProgressCommandHandler : IRequestHandler<UpdateSetupAssistantProgressCommand>
{
    private readonly ISalonContextService _salonContextService;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateSetupAssistantProgressCommandHandler( ISalonContextService salonContextService, IUnitOfWork unitOfWork)
    {
        _salonContextService = salonContextService;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(UpdateSetupAssistantProgressCommand request, CancellationToken cancellationToken)
    {
        var salon = await _salonContextService.GetCurrentSalonAsync(cancellationToken);

        if (salon is null)
            throw new NotFoundException("Aucun salon n'est associé à cet utilisateur.");

        try
        {
            switch (request.Action)
            {
                case SetupAssistantProgressAction.Start:
                    salon.StartSetupAssistant(SetupAssistantStep.Welcome);
                    break;

                case SetupAssistantProgressAction.ChangeStep:
                    salon.ChangeSetupAssistantStep(request.Step ?? throw new InvalidOperationException("L'étape de configuration est obligatoire."));
                    break;

                case SetupAssistantProgressAction.Defer:
                    salon.DeferSetupAssistant();
                    break;

                case SetupAssistantProgressAction.Resume:
                    salon.ResumeSetupAssistant();
                    break;

                case SetupAssistantProgressAction.Complete:
                    salon.CompleteSetupAssistant();
                    break;

                default:
                    throw new InvalidOperationException("L'action de configuration est invalide.");
            }
        }
        catch (InvalidOperationException exception)
        {
            throw new ConflictException(exception.Message);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
