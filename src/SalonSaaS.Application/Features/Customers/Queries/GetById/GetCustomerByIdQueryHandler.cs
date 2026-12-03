using MediatR;
using SalonSaaS.Application.Common.Exceptions;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Customers.Queries.GetById;

public class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, GetCustomerByIdResponse>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly ISalonContextService _salonContext;

    public GetCustomerByIdQueryHandler(ICustomerRepository customerRepository, ISalonContextService salonContext)
    {
        _customerRepository = customerRepository;
        _salonContext = salonContext;
    }

    public async Task<GetCustomerByIdResponse> Handle(GetCustomerByIdQuery request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue || salonId.Value == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var customer = await _customerRepository.GetByIdAsync(request.Id, salonId.Value, cancellationToken);

        if (customer is null)
            throw new NotFoundException("Le client demandé est introuvable.");

        return new GetCustomerByIdResponse(
            customer.Id,
            customer.FirstName,
            customer.LastName,
            customer.PhoneNumber,
            customer.Email,
            customer.Note,
            customer.CreatedAt
        );
    }
}
