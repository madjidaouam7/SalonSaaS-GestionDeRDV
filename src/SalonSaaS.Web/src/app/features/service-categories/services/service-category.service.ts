import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import {
  ChangeServiceCategoryStatusRequest,
  ChangeServiceCategoryStatusResponse,
  CreateServiceCategoryRequest,
  ServiceCategoryResponse,
  UpdateServiceCategoryRequest
} from '../models/service-category.models';

@Injectable({
  providedIn: 'root'
})
export class ServiceCategoryService {
  private readonly http = inject(HttpClient);

  private readonly apiUrl = '/api/servicecategories';

  getAll(): Observable<ServiceCategoryResponse[]> {
    return this.http.get<ServiceCategoryResponse[]>(this.apiUrl);
  }

  getById(id: string): Observable<ServiceCategoryResponse> {
    return this.http.get<ServiceCategoryResponse>(`${this.apiUrl}/${id}`);
  }

  create(request: CreateServiceCategoryRequest): Observable<ServiceCategoryResponse> {
    return this.http.post<ServiceCategoryResponse>(this.apiUrl, request);
  }

  update(
    id: string,
    request: UpdateServiceCategoryRequest
  ): Observable<ServiceCategoryResponse> {
    return this.http.put<ServiceCategoryResponse>(`${this.apiUrl}/${id}`, request);
  }

  delete(id: string): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }

  changeStatus(
    id: string,
    request: ChangeServiceCategoryStatusRequest
  ): Observable<ChangeServiceCategoryStatusResponse> {
    return this.http.patch<ChangeServiceCategoryStatusResponse>(
      `${this.apiUrl}/${id}/status`,
      request
    );
  }
}
