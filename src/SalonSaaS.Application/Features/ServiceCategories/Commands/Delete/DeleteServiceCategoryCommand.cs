using MediatR;

namespace SalonSaaS.Application.Features.ServiceCategories.Commands.Delete;

public sealed record DeleteServiceCategoryCommand(Guid Id) : IRequest;