export enum AppointmentStatus {
    Confirmed = 1,
    Completed = 2,
    Cancelled = 3,
    NoShow = 4
}

export interface AppointmentItemResponse {
    serviceId: string;
    serviceName: string;
    servicePrice: number;
    serviceDurationMinutes: number;
}

export interface AppointmentResponse {
    id: string;
    customerId: string;
    customerName: string;
    customerPhoneNumber: string;
    employeeId: string;
    employeeName: string;
    startAt: string;
    endAt: string;
    status: AppointmentStatus;
    internalNote: string | null;
    cancellationReason: string | null;
    cancelledAt: string | null;
    totalPrice: number;
    totalDurationMinutes: number;
    items: AppointmentItemResponse[];
}

export interface AppointmentFilters {
    startAt?: string;
    endAt?: string;
    employeeId?: string;
    customerId?: string;
    status?: AppointmentStatus;
}

export interface CreateAppointmentRequest {
    employeeId: string;
    serviceIds: string[];
    startAt: string;
    firstName: string;
    lastName: string;
    phoneNumber: string;
    email: string | null;
    note: string | null;
    isPublic: false;
}

export interface CreateAppointmentResponse {
    id: string;
    employeeName: string;
    customerName: string;
    customerPhoneNumber: string;
    startAt: string;
    endAt: string;
    totalPrice: number;
    totalDurationMinutes: number;
    status: string;
}

export interface ChangeAppointmentStatusRequest {
    status: AppointmentStatus;
    cancellationReason?: string | null;
}

export interface ChangeAppointmentStatusResponse {
    id: string;
    status: AppointmentStatus;
    cancellationReason: string | null;
    cancelledAt: string | null;
}