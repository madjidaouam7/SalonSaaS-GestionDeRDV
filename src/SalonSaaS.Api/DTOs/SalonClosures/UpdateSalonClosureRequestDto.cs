namespace SalonSaaS.Api.DTOs.SalonClosures;

public record UpdateSalonClosureRequestDto(
    DateTime StartDateTime,
    DateTime EndDateTime,
    string? Reason);