using SalonSaaS.Application.Common.Interfaces;

namespace SalonSaaS.Infrastructure.Persistence;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly SalonSaaSDbContext _dbContext;

    public UnitOfWork(SalonSaaSDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
