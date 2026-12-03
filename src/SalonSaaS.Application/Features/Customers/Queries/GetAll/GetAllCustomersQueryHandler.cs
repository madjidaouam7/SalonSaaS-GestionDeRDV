using MediatR;
using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Application.Features.Customers.Queries.GetAll;

public class GetAllCustomersQueryHandler : IRequestHandler<GetAllCustomersQuery, IReadOnlyCollection<GetAllCustomersResponse>>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly ISalonContextService _salonContext;

    public GetAllCustomersQueryHandler(ICustomerRepository customerRepository, ISalonContextService salonContext)
    {
        _customerRepository = customerRepository;
        _salonContext = salonContext;
    }

    public async Task<IReadOnlyCollection<GetAllCustomersResponse>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
    {
        var salonId = await _salonContext.GetCurrentSalonIdAsync(cancellationToken);

        if (!salonId.HasValue || salonId.Value == Guid.Empty)
            throw new UnauthorizedAccessException("Aucun salon n'est associé à cet utilisateur.");

        var customers = await _customerRepository.GetAllAsync(salonId.Value, cancellationToken);

        return customers.Select(x => new GetAllCustomersResponse(
            x.Id,
            x.FirstName,
            x.LastName,
            x.PhoneNumber,
            x.Email,
            x.Note,
            x.CreatedAt
        )).ToList();
    }
}
