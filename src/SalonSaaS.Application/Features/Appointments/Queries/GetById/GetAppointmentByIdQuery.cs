using MediatR;
using SalonSaaS.Application.Features.Appointments.Queries.GetAll;

namespace SalonSaaS.Application.Features.Appointments.Queries.GetById;

public sealed record GetAppointmentByIdQuery(Guid AppointmentId)
    : IRequest<GetAllAppointmentsQueryResponse>;