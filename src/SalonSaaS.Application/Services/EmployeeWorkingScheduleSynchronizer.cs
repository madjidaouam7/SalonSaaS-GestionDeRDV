using SalonSaaS.Application.Common.Interfaces;
using SalonSaaS.Domain.Entities;
using SalonSaaS.Domain.Enums;

namespace SalonSaaS.Application.Services;

public sealed class EmployeeWorkingScheduleSynchronizer : IEmployeeWorkingScheduleSynchronizer
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IEmployeeWorkingPeriodRepository _employeeWorkingPeriodRepository;

    public EmployeeWorkingScheduleSynchronizer(IEmployeeRepository employeeRepository, IEmployeeWorkingPeriodRepository employeeWorkingPeriodRepository)
    {
        _employeeRepository = employeeRepository;
        _employeeWorkingPeriodRepository = employeeWorkingPeriodRepository;
    }

    public async Task SynchronizeAsync(Guid salonId, IReadOnlyCollection<SalonWorkingPeriod> salonWorkingPeriods, CancellationToken cancellationToken)
    {
        var employees = await _employeeRepository.GetAllAsync(salonId, cancellationToken);

        foreach (var employee in employees)
        {
            var employeePeriods = await _employeeWorkingPeriodRepository.GetAllAsync(salonId, employee.Id, cancellationToken);

            var newPeriods = employee.WorkingScheduleMode == EmployeeWorkingScheduleMode.Default
                ? []
                : BuildCustomSchedule(salonId, employee.Id, employeePeriods, salonWorkingPeriods);

            foreach (var period in employeePeriods)
                _employeeWorkingPeriodRepository.Delete(period);

            foreach (var period in newPeriods)
                await _employeeWorkingPeriodRepository.AddAsync(period, cancellationToken);
        }
    }

    private static List<EmployeeWorkingPeriod> BuildCustomSchedule(Guid salonId, Guid employeeId, IReadOnlyCollection<EmployeeWorkingPeriod> employeePeriods, IReadOnlyCollection<SalonWorkingPeriod> salonWorkingPeriods)
    {
        var result = new List<EmployeeWorkingPeriod>();

        foreach (var employeePeriod in employeePeriods)
        {
            var salonPeriodsForDay = salonWorkingPeriods
                .Where(x => x.DayOfWeek == employeePeriod.DayOfWeek)
                .OrderBy(x => x.StartTime);

            foreach (var salonPeriod in salonPeriodsForDay)
            {
                var startTime = employeePeriod.StartTime > salonPeriod.StartTime
                    ? employeePeriod.StartTime
                    : salonPeriod.StartTime;

                var endTime = employeePeriod.EndTime < salonPeriod.EndTime
                    ? employeePeriod.EndTime
                    : salonPeriod.EndTime;

                if (startTime < endTime)
                {
                    result.Add(new EmployeeWorkingPeriod(
                        salonId,
                        employeeId,
                        employeePeriod.DayOfWeek,
                        startTime,
                        endTime));
                }
            }
        }

        return result
            .OrderBy(x => x.DayOfWeek)
            .ThenBy(x => x.StartTime)
            .ToList();
    }
}
