export enum EmployeeWorkingScheduleMode {
    Default = 1,
    Custom = 2
}

export interface EmployeeResponse {
    id: string;
    firstName: string;
    lastName: string | null;
    phoneNumber: string | null;
    email: string | null;
    photoUrl: string | null;
    description: string | null;
    isActive: boolean;
    createdAt: string;
    workingScheduleMode: EmployeeWorkingScheduleMode;
    daysOff: EmployeeDayOfWeek[];
}

export type EmployeeDayOfWeek = 0 | 1 | 2 | 3 | 4 | 5 | 6;

export interface SetEmployeeDayOffRequest {
    dayOfWeek: EmployeeDayOfWeek;
    isDayOff: boolean;
}

export interface SetEmployeeDayOffResponse {
    daysOff: EmployeeDayOfWeek[];
}

export interface CreateEmployeeRequest {
    firstName: string;
    lastName: string | null;
    phoneNumber: string | null;
    email: string | null;
    photoUrl: string | null;
    description: string | null;
}

export interface UpdateEmployeeRequest {
    firstName: string;
    lastName: string | null;
    phoneNumber: string | null;
    email: string | null;
    photoUrl: string | null;
    description: string | null;
}

export interface EmployeesByServiceResponse {
    employees: EmployeeByService[];
}

export interface EmployeeByService {
    id: string;
    firstName: string;
    lastName: string | null;
}
