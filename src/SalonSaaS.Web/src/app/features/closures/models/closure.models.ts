export interface CreateClosureRequest {
    startDateTime: string;
    endDateTime: string;
    reason: string | null;
}

export interface SalonClosureRecord {
    id: string;
    startDateTime: string;
    endDateTime: string;
    reason: string | null;
    createdAt: string;
}

export interface SalonClosuresResponse {
    closures: SalonClosureRecord[];
}

export interface EmployeeTimeOffRecord {
    id: string;
    employeeId: string;
    startDateTime: string;
    endDateTime: string;
    reason: string | null;
    createdAt: string;
}

export interface EmployeeTimeOffView extends EmployeeTimeOffRecord {
    employeeName: string;
}

export interface CreateSalonClosureResponse extends SalonClosureRecord {}

export interface CreateEmployeeTimeOffResponse extends EmployeeTimeOffRecord {}
