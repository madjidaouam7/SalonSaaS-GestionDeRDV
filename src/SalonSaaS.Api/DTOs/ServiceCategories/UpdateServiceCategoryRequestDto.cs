namespace SalonSaaS.Api.DTOs.ServiceCategories;

public sealed record UpdateServiceCategoryRequestDto(
    string Name,
    int DisplayOrder);