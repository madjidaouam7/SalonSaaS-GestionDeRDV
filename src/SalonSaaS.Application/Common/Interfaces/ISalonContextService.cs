using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Common.Interfaces;

public interface ISalonContextService
{
    Task<Guid?> GetCurrentSalonIdAsync(CancellationToken cancellationToken);
    
    Task<Salon?> GetCurrentSalonAsync(CancellationToken cancellationToken);
}
