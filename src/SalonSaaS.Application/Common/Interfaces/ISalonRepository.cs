using SalonSaaS.Domain.Entities;

namespace SalonSaaS.Application.Common.Interfaces;

public interface ISalonRepository
{
    Task<Salon?> GetByIdAsync(Guid salonId, CancellationToken cancellationToken);

    Task<Salon?> GetBySlugAsync(string slug, CancellationToken cancellationToken);

    Task<bool> SlugExistsAsync(string slug, Guid? excludedSalonId, CancellationToken cancellationToken);
}