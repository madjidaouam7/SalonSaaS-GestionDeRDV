
using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Features.Customers.Commands.Update;

public class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, UpdateCustomerResponse>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly ISalonContextService _salonContext;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateCustomerCommandHandler(ICustomerRepository customerRepository, ISalonContextService salonContext, IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _salonContext = salonContext;
        _unitOfWork = unitOfWork;
    }

    public async Task<UpdateCustomerResponse> Handle(UpdateCustomerCommand request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue || salonId.Value == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var customer = await _customerRepository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (customer is null)
            throw new NotFoundException("Le client demandé est introuvable.");

        var normalizedPhoneNumber = NormalizePhoneNumber(request.PhoneNumber);

        var phoneNumberExists = await _customerRepository.PhoneNumberExistsAsync(salonId.Value, normalizedPhoneNumber, customer.Id, cancellationToken);

        if (phoneNumberExists)
            throw new ConflictException("Ce numéro de téléphone est déjà utilisé par un autre client.");

        customer.UpdateInformation(request.FirstName, request.LastName, request.PhoneNumber, request.Email, request.Note);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new UpdateCustomerResponse(
            customer.Id,
            customer.FirstName,
            customer.LastName,
            customer.PhoneNumber,
            customer.Email,
            customer.Note,
            customer.CreatedAt
        );
    }

    private static string NormalizePhoneNumber(string phoneNumber)
    {
        return phoneNumber.Trim()
            .Replace(" ", "")
            .Replace("-", "")
            .Replace("(", "")
            .Replace(")", "")
            .Replace(".", "");
    }
}
