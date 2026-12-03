
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
    SalonWorkingPeriodResponse,
    GetAllSalonWorkingPeriodsResponse,
    CreateSalonWorkingPeriodRequest,
    UpdateSalonWorkingPeriodRequest
} from '../models/salon-working-period.models';

@Injectable({
    providedIn: 'root'
})
export class SalonWorkingPeriodService {
    private readonly http = inject(HttpClient);
    private readonly apiUrl = '/api/salonworkingperiods';

    getAll(): Observable<GetAllSalonWorkingPeriodsResponse> {
        return this.http.get<GetAllSalonWorkingPeriodsResponse>(this.apiUrl);
    }

    create(
        request: CreateSalonWorkingPeriodRequest
    ): Observable<SalonWorkingPeriodResponse[]> {
        return this.http.post<SalonWorkingPeriodResponse[]>(this.apiUrl, request);
    }

    update(
        id: string,
        request: UpdateSalonWorkingPeriodRequest
    ): Observable<void> {
        return this.http.put<void>(`${this.apiUrl}/${id}`, request);
    }

    delete(id: string): Observable<void> {
        return this.http.delete<void>(`${this.apiUrl}/${id}`);
    }
}
