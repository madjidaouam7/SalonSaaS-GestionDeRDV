
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
    EmployeeResponse,
    CreateEmployeeRequest,
    UpdateEmployeeRequest,
    SetEmployeeDayOffRequest,
    SetEmployeeDayOffResponse
} from '../models/employee.models';

@Injectable({
    providedIn: 'root'
})
export class EmployeeService {
    private readonly http = inject(HttpClient);
    private readonly apiUrl = '/api/employees';

    getAll(): Observable<EmployeeResponse[]> {
        return this.http.get<EmployeeResponse[]>(this.apiUrl);
    }

    getById(id: string): Observable<EmployeeResponse> {
        return this.http.get<EmployeeResponse>(`${this.apiUrl}/${id}`);
    }

    create(request: CreateEmployeeRequest): Observable<EmployeeResponse> {
        return this.http.post<EmployeeResponse>(this.apiUrl, request);
    }

    update(
        id: string,
        request: UpdateEmployeeRequest
    ): Observable<EmployeeResponse> {
        return this.http.put<EmployeeResponse>(`${this.apiUrl}/${id}`, request);
    }

    uploadPhoto(id: string, file: File): Observable<void> {
        const formData = new FormData();
        formData.append('file', file, file.name);

        return this.http.post<void>(`${this.apiUrl}/${id}/photo`, formData);
    }

    deletePhoto(id: string): Observable<void> {
        return this.http.delete<void>(`${this.apiUrl}/${id}/photo`);
    }

    delete(id: string): Observable<void> {
        return this.http.delete<void>(`${this.apiUrl}/${id}`);
    }

    changeStatus(id: string, isActive: boolean): Observable<void> {
        return this.http.patch<void>(`${this.apiUrl}/${id}/status`, isActive);
    }

    resetWorkingSchedule(employeeId: string): Observable<void> {
        return this.http.put<void>(
            `${this.apiUrl}/${employeeId}/working-schedule/reset`,
            {}
        );
    }

    setDayOff(
        employeeId: string,
        request: SetEmployeeDayOffRequest
    ): Observable<SetEmployeeDayOffResponse> {
        return this.http.put<SetEmployeeDayOffResponse>(
            `${this.apiUrl}/${employeeId}/days-off`,
            request
        );
    }
}
