namespace SalonSaaS.Domain.Entities;

public class EmployeeService
{
    public Guid Id { get; private set; }
    public Guid SalonId { get; private set; }
    public Guid EmployeeId { get; private set; }
    public Guid ServiceId { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private EmployeeService() { } // Utilisé par EF Core.

    public EmployeeService(Guid salonId, Guid employeeId, Guid serviceId)
    {
        if (salonId == Guid.Empty)
            throw new ArgumentException("Le salon est obligatoire.", nameof(salonId));

        if (employeeId == Guid.Empty)
            throw new ArgumentException("L'employé est obligatoire.", nameof(employeeId));

        if (serviceId == Guid.Empty)
            throw new ArgumentException("Le service est obligatoire.", nameof(serviceId));

        Id = Guid.NewGuid();
        SalonId = salonId;
        EmployeeId = employeeId;
        ServiceId = serviceId;
        CreatedAt = DateTime.UtcNow;
    }
}