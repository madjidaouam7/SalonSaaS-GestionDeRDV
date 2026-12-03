using MediatR;

namespace SalonSaaS.Application.Features.ServiceCategories.Queries.GetById;

public sealed record GetServiceCategoryByIdQuery(Guid Id)
    : IRequest<ServiceCategoryDetailsResponse>;