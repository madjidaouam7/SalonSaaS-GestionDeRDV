import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import {
    CreateClosureRequest,
    CreateEmployeeTimeOffResponse,
    CreateSalonClosureResponse,
    EmployeeTimeOffRecord,
    SalonClosuresResponse
} from '../models/closure.models';

@Injectable({
    providedIn: 'root'
})
export class ClosureService {
    private readonly http = inject(HttpClient);
    private readonly salonClosuresUrl = '/api/salonclosures';
    private readonly employeesUrl = '/api/employees';

    getSalonClosures(): Observable<SalonClosuresResponse> {
        return this.http.get<SalonClosuresResponse>(this.salonClosuresUrl);
    }

    createSalonClosure(
        request: CreateClosureRequest
    ): Observable<CreateSalonClosureResponse> {
        return this.http.post<CreateSalonClosureResponse>(
            this.salonClosuresUrl,
            request
        );
    }

    deleteSalonClosure(id: string): Observable<void> {
        return this.http.delete<void>(`${this.salonClosuresUrl}/${id}`);
    }

    getEmployeeTimeOffs(employeeId: string): Observable<EmployeeTimeOffRecord[]> {
        return this.http.get<EmployeeTimeOffRecord[]>(
            `${this.employeesUrl}/${employeeId}/time-offs`
        );
    }

    createEmployeeTimeOff(
        employeeId: string,
        request: CreateClosureRequest
    ): Observable<CreateEmployeeTimeOffResponse> {
        return this.http.post<CreateEmployeeTimeOffResponse>(
            `${this.employeesUrl}/${employeeId}/time-offs`,
            request
        );
    }

    deleteEmployeeTimeOff(employeeId: string, id: string): Observable<void> {
        return this.http.delete<void>(
            `${this.employeesUrl}/${employeeId}/time-offs/${id}`
        );
    }
}
