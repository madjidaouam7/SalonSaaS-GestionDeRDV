namespace SalonSaaS.Domain;

public static class SalonTimeZone
{
    public const string Id = "Africa/Algiers";

    public static TimeZoneInfo Zone { get; } = TimeZoneInfo.FindSystemTimeZoneById(Id);

    public static DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Zone);

    public static DateTime ToUtc(DateTime salonDateTime)
    {
        return salonDateTime.Kind switch
        {
            DateTimeKind.Utc => salonDateTime,
            DateTimeKind.Local => salonDateTime.ToUniversalTime(),
            DateTimeKind.Unspecified when !Zone.IsInvalidTime(salonDateTime) =>
                TimeZoneInfo.ConvertTimeToUtc(salonDateTime, Zone),
            DateTimeKind.Unspecified =>
                throw new ArgumentException("L'heure locale du salon n'existe pas dans ce fuseau horaire.", nameof(salonDateTime)),
            _ => throw new ArgumentException("La date doit être exprimée en UTC ou en heure locale du salon.", nameof(salonDateTime))
        };
    }

    public static DateTime ToSalonTime(DateTime utcDateTime)
    {
        var utc = utcDateTime.Kind == DateTimeKind.Local
            ? utcDateTime.ToUniversalTime()
            : DateTime.SpecifyKind(utcDateTime, DateTimeKind.Utc);
        return TimeZoneInfo.ConvertTimeFromUtc(utc, Zone);
    }

    public static DateTime AsUtc(DateTime dateTime)
    {
        return DateTime.SpecifyKind(dateTime, DateTimeKind.Utc);
    }
}
