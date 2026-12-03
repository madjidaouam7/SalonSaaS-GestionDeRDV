import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
    EmployeeWorkingPeriodResponse,
    EmployeeWorkingPeriodsResponse,
    CreateEmployeeWorkingPeriodRequest,
    UpdateEmployeeWorkingPeriodRequest
} from '../models/employee-working-period.models';

@Injectable({
    providedIn: 'root'
})
export class EmployeeWorkingPeriodService {

    private readonly http = inject(HttpClient);

    private readonly apiUrl = '/api/employeeworkingperiods';

    getAll(employeeId: string): Observable<EmployeeWorkingPeriodsResponse> {
        return this.http.get<EmployeeWorkingPeriodsResponse>(
            `${this.apiUrl}/employee/${employeeId}`
        );
    }

    getById(id: string): Observable<EmployeeWorkingPeriodResponse> {
        return this.http.get<EmployeeWorkingPeriodResponse>(
            `${this.apiUrl}/${id}`
        );
    }

    create(
        employeeId: string,
        request: CreateEmployeeWorkingPeriodRequest
    ): Observable<EmployeeWorkingPeriodResponse> {
        return this.http.post<EmployeeWorkingPeriodResponse>(
            `${this.apiUrl}/${employeeId}`,
            request
        );
    }

    update(
        id: string,
        request: UpdateEmployeeWorkingPeriodRequest
    ): Observable<EmployeeWorkingPeriodResponse> {
        return this.http.put<EmployeeWorkingPeriodResponse>(
            `${this.apiUrl}/${id}`,
            request
        );
    }

    delete(id: string): Observable<void> {
        return this.http.delete<void>(
            `${this.apiUrl}/${id}`
        );
    }
}