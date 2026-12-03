import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, defer, of } from 'rxjs';
import { finalize, shareReplay, tap } from 'rxjs/operators';

import {
  AvailableAppointmentSlotResponse,
  CreatePublicAppointmentRequest,
  CreatePublicAppointmentResponse,
  PublicEmployeeResponse,
  PublicEmployeesByServiceResponse,
  PublicSalonResponse,
  PublicServiceCategoryResponse,
  PublicServiceResponse
} from '../models/public-booking.models';
import { BookingSessionService } from './booking-session.service';

@Injectable({
  providedIn: 'root'
})
export class PublicBookingService {
  private readonly http = inject(HttpClient);
  private readonly bookingSession = inject(BookingSessionService);
  private readonly apiUrl = '/api/public';
  private readonly availabilityCache = new Map<string, AvailableAppointmentSlotResponse[]>();
  private readonly availabilityRequests = new Map<
    string,
    Observable<AvailableAppointmentSlotResponse[]>
  >();

  getSalonBySlug(slug?: string): Observable<PublicSalonResponse> {
    return this.withSalonContext((salonSlug, headers) =>
      this.http.get<PublicSalonResponse>(
        `${this.apiUrl}/salons/${encodeURIComponent(salonSlug)}`,
        { headers }
      ), slug);
  }

  getServiceCategories(): Observable<PublicServiceCategoryResponse[]> {
    return this.withSalonContext((_, headers) =>
      this.http.get<PublicServiceCategoryResponse[]>(
        `${this.apiUrl}/servicecategories`,
        { headers }
      ));
  }

  getServices(): Observable<PublicServiceResponse[]> {
    return this.withSalonContext((_, headers) =>
      this.http.get<PublicServiceResponse[]>(`${this.apiUrl}/services`, { headers }));
  }

  getEmployees(): Observable<PublicEmployeeResponse[]> {
    return this.withSalonContext((_, headers) =>
      this.http.get<PublicEmployeeResponse[]>(`${this.apiUrl}/employees`, { headers }));
  }

  getEmployeesByService(serviceId: string): Observable<PublicEmployeesByServiceResponse> {
    return this.withSalonContext((_, headers) =>
      this.http.get<PublicEmployeesByServiceResponse>(
        `${this.apiUrl}/employees/by-service/${encodeURIComponent(serviceId)}`,
        { headers }
      ));
  }

  getAvailableSlots(
    employeeId: string,
    serviceIds: readonly string[],
    date: string
  ): Observable<AvailableAppointmentSlotResponse[]> {
    return this.withSalonContext((salonSlug, headers) => {
      const uniqueServiceIds = [...new Set(serviceIds)];
      const cacheKey = this.createAvailabilityCacheKey(
        salonSlug,
        employeeId,
        uniqueServiceIds,
        date
      );
      const cachedSlots = this.availabilityCache.get(cacheKey);
      if (cachedSlots) {
        return of(cachedSlots);
      }

      const pendingRequest = this.availabilityRequests.get(cacheKey);
      if (pendingRequest) {
        return pendingRequest;
      }

      let params = new HttpParams()
        .set('EmployeeId', employeeId)
        .set('Date', date);

      for (const serviceId of uniqueServiceIds) {
        params = params.append('ServiceIds', serviceId);
      }

      const request = this.http.get<AvailableAppointmentSlotResponse[]>(
        `${this.apiUrl}/appointments/available-slots`,
        { headers, params }
      ).pipe(
        tap(slots => this.availabilityCache.set(cacheKey, slots)),
        finalize(() => this.availabilityRequests.delete(cacheKey)),
        shareReplay({ bufferSize: 1, refCount: true })
      );

      this.availabilityRequests.set(cacheKey, request);
      return request;
    });
  }

  invalidateAvailableSlots(
    salonSlug: string,
    employeeId: string,
    serviceIds: readonly string[],
    date: string
  ): void {
    const cacheKey = this.createAvailabilityCacheKey(
      salonSlug,
      employeeId,
      [...new Set(serviceIds)],
      date
    );
    this.availabilityCache.delete(cacheKey);
  }

  createPublicAppointment(
    request: CreatePublicAppointmentRequest
  ): Observable<CreatePublicAppointmentResponse> {
    return this.withSalonContext((_, headers) =>
      this.http.post<CreatePublicAppointmentResponse>(
        `${this.apiUrl}/appointments`,
        request,
        { headers }
      ));
  }

  private withSalonContext<T>(
    request: (salonSlug: string, headers: HttpHeaders) => Observable<T>,
    slugOverride?: string
  ): Observable<T> {
    return defer(() => {
      const requestedSlug = slugOverride?.trim().toLowerCase();
      const salonSlug = requestedSlug || this.bookingSession.salonSlug;

      if (!salonSlug) {
        throw new Error(
          'Slug du salon introuvable. En local, ajoutez le paramètre ?salonSlug=<slug>.'
        );
      }

      if (requestedSlug) {
        this.bookingSession.setSalonSlug(requestedSlug);
      }

      const headers = new HttpHeaders().set('X-Salon-Slug', salonSlug);
      return request(salonSlug, headers);
    });
  }

  private createAvailabilityCacheKey(
    salonSlug: string,
    employeeId: string,
    serviceIds: readonly string[],
    date: string
  ): string {
    return [salonSlug, employeeId, [...serviceIds].sort().join(','), date].join('|');
  }
}
