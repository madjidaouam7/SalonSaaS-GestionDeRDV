using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Common.Interfaces;

public interface ICustomerRepository
{
    Task AddAsync(Customer customer, CancellationToken cancellationToken);

    Task<Customer?> GetByIdAsync(Guid id, Guid salonId, CancellationToken cancellationToken);

    Task<IReadOnlyCollection<Customer>> GetAllAsync(Guid salonId, CancellationToken cancellationToken);

    Task<Customer?> GetByPhoneNumberAsync(Guid salonId, string phoneNumber, CancellationToken cancellationToken);

    Task<bool> PhoneNumberExistsAsync(Guid salonId, string phoneNumber, Guid? excludedCustomerId, CancellationToken cancellationToken);
}
