
import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import {
    CreateServiceRequest,
    ServiceResponse,
    UpdateServiceRequest
} from '../models/service.models';

@Injectable({
    providedIn: 'root'
})
export class ServiceService {
    private readonly http = inject(HttpClient);

    private readonly apiUrl = '/api/services';

    getAll(): Observable<ServiceResponse[]> {
        return this.http.get<ServiceResponse[]>(this.apiUrl);
    }

    getById(id: string): Observable<ServiceResponse> {
        return this.http.get<ServiceResponse>(`${this.apiUrl}/${id}`);
    }

    create(request: CreateServiceRequest): Observable<ServiceResponse> {
        return this.http.post<ServiceResponse>(this.apiUrl, request);
    }

    update(id: string, request: UpdateServiceRequest): Observable<void> {
        return this.http.put<void>(`${this.apiUrl}/${id}`, request);
    }

    delete(id: string): Observable<void> {
        return this.http.delete<void>(`${this.apiUrl}/${id}`);
    }

    changeStatus(id: string, isActive: boolean): Observable<void> {
        return this.http.patch<void>(
            `${this.apiUrl}/${id}/status`,
            isActive
        );
    }
}
