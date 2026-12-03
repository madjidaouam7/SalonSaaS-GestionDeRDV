namespace SalonSaaS.Api.DTOs.Services;

public sealed record UpdateServiceRequestDto(
    Guid ServiceCategoryId,
    string Name,
    string? Description,
    decimal Price,
    int DurationMinutes
);