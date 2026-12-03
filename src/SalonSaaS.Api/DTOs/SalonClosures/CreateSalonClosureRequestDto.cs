namespace SalonSaaS.Api.DTOs.SalonClosures;

public record CreateSalonClosureRequestDto(
    DateTime StartDateTime,
    DateTime EndDateTime,
    string? Reason);