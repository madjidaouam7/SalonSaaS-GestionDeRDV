using Microsoft.EntityFrameworkCore;
using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Infrastructure.Persistence;

namespace SalonSaaS.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly SalonSaaSDbContext _dbContext;

    public CustomerRepository(SalonSaaSDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Customer customer, CancellationToken cancellationToken)
    {
        await _dbContext.Customers.AddAsync(customer, cancellationToken);
    }

    public Task<Customer?> GetByIdAsync(Guid id, Guid salonId, CancellationToken cancellationToken)
    {
        return _dbContext.Customers.FirstOrDefaultAsync(
            x => x.Id == id && x.SalonId == salonId,
            cancellationToken
        );
    }

    public async Task<IReadOnlyCollection<Customer>> GetAllAsync(Guid salonId, CancellationToken cancellationToken)
    {
        return await _dbContext.Customers
            .AsNoTracking()
            .Where(x => x.SalonId == salonId)
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .ToListAsync(cancellationToken);
    }

    public Task<Customer?> GetByPhoneNumberAsync(Guid salonId, string phoneNumber, CancellationToken cancellationToken)
    {
        return _dbContext.Customers.FirstOrDefaultAsync(
            x => x.SalonId == salonId && x.PhoneNumber == phoneNumber,
            cancellationToken
        );
    }

    public Task<bool> PhoneNumberExistsAsync(Guid salonId, string phoneNumber, Guid? excludedCustomerId, CancellationToken cancellationToken)
    {
        return _dbContext.Customers.AnyAsync(
            x => x.SalonId == salonId &&
                 x.PhoneNumber == phoneNumber &&
                 (!excludedCustomerId.HasValue || x.Id != excludedCustomerId.Value),
            cancellationToken
        );
    }
}
