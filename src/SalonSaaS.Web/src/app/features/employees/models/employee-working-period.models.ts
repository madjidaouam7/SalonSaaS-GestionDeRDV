import type { EmployeeDayOfWeek } from './employee.models';

export type { EmployeeDayOfWeek } from './employee.models';

export interface EmployeeWorkingPeriodResponse {
    id: string;
    employeeId: string;
    dayOfWeek: EmployeeDayOfWeek;
    startTime: string;
    endTime: string;
}

export interface EmployeeWorkingPeriodsResponse {
    workingPeriods: EmployeeWorkingPeriodResponse[];
}

export interface CreateEmployeeWorkingPeriodRequest {
    dayOfWeek: EmployeeDayOfWeek;
    startTime: string;
    endTime: string;
}

export interface UpdateEmployeeWorkingPeriodRequest {
    dayOfWeek: EmployeeDayOfWeek;
    startTime: string;
    endTime: string;
}