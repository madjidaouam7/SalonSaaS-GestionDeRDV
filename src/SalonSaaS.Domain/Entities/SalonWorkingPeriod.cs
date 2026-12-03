namespace SalonSaaS.Domain.Entities;

public class SalonWorkingPeriod
{
    public Guid Id { get; private set; }
    public Guid SalonId { get; private set; }

    public DayOfWeek DayOfWeek { get; private set; }

    public TimeOnly StartTime { get; private set; }
    public TimeOnly EndTime { get; private set; }

    private SalonWorkingPeriod() { } // Utilisé par EF Core.

    public SalonWorkingPeriod(Guid salonId, DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime)
    {
        if (salonId == Guid.Empty)
            throw new ArgumentException("Le salon est obligatoire.", nameof(salonId));

        if (startTime >= endTime)
            throw new ArgumentException("L'heure de fin doit être postérieure à l'heure de début.");

        if (!Enum.IsDefined(dayOfWeek))
            throw new ArgumentException("Le jour de la semaine est invalide.", nameof(dayOfWeek));

        Id = Guid.NewGuid();
        SalonId = salonId;
        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
    }


    public void UpdateHours(TimeOnly startTime, TimeOnly endTime)
    {
        if (startTime >= endTime)
            throw new ArgumentException("L'heure de fin doit être postérieure à l'heure de début.");

        StartTime = startTime;
        EndTime = endTime;
    }

    public void ChangeDayOfWeek(DayOfWeek newDay)
    {
        if (!Enum.IsDefined(newDay))
            throw new ArgumentException("Le jour de la semaine est invalide.", nameof(newDay));

        DayOfWeek = newDay;
    }
}