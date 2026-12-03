namespace SalonSaaS.Domain.Entities;

public class EmployeeDayOff
{
    public Guid SalonId { get; private set; }
    public Guid EmployeeId { get; private set; }
    public DayOfWeek DayOfWeek { get; private set; }

    private EmployeeDayOff() { }

    internal EmployeeDayOff(Guid salonId, Guid employeeId, DayOfWeek dayOfWeek)
    {
        SalonId = salonId;
        EmployeeId = employeeId;
        DayOfWeek = dayOfWeek;
    }
}
