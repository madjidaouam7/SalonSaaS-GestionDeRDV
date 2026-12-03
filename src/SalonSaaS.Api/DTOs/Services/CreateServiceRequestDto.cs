namespace SalonSaaS.Api.DTOs.Services;

public sealed record CreateServiceRequestDto(
    Guid ServiceCategoryId,
    string Name,
    string? Description,
    decimal Price,
    int DurationMinutes);