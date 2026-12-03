import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import {
    AppointmentFilters,
    AppointmentResponse,
    ChangeAppointmentStatusRequest,
    ChangeAppointmentStatusResponse,
    CreateAppointmentRequest,
    CreateAppointmentResponse
} from '../models/appointment.models';

@Injectable({
    providedIn: 'root'
})
export class AppointmentService {
    private readonly http = inject(HttpClient);
    private readonly apiUrl = '/api/owner/appointments';

    getAll(filters: AppointmentFilters = {}): Observable<AppointmentResponse[]> {
        let params = new HttpParams();

        if (filters.startAt) {
            params = params.set('StartAt', filters.startAt);
        }

        if (filters.endAt) {
            params = params.set('EndAt', filters.endAt);
        }

        if (filters.employeeId) {
            params = params.set('EmployeeId', filters.employeeId);
        }

        if (filters.customerId) {
            params = params.set('CustomerId', filters.customerId);
        }

        if (filters.status !== undefined) {
            params = params.set('Status', filters.status);
        }

        return this.http.get<AppointmentResponse[]>(this.apiUrl, { params });
    }

    getById(appointmentId: string): Observable<AppointmentResponse> {
        return this.http.get<AppointmentResponse>(
            `${this.apiUrl}/${appointmentId}`
        );
    }

    create(
        request: CreateAppointmentRequest
    ): Observable<CreateAppointmentResponse> {
        return this.http.post<CreateAppointmentResponse>(
            this.apiUrl,
            request
        );
    }

    changeStatus(
        appointmentId: string,
        request: ChangeAppointmentStatusRequest
    ): Observable<ChangeAppointmentStatusResponse> {
        return this.http.patch<ChangeAppointmentStatusResponse>(
            `${this.apiUrl}/${appointmentId}/status`,
            request
        );
    }
}