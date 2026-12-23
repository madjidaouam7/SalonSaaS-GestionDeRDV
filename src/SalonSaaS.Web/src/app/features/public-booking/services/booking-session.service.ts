import { DOCUMENT } from '@angular/common';
import { Injectable, inject, signal } from '@angular/core';

export type BookingStep = 'services' | 'employee' | 'date' | 'customer';

export interface BookingCustomerDetails {
  firstName: string;
  lastName: string;
  phoneNumber: string;
  email: string | null;
  note: string | null;
}

export interface BookingSessionState {
  salonSlug: string | null;
  activeCategoryId: string | null;
  selectedServiceIds: readonly string[];
  selectedEmployeeId: string | null;
  selectedDate: string | null;
  selectedStartAt: string | null;
  customerDetails: BookingCustomerDetails | null;
}

@Injectable({
  providedIn: 'root'
})
export class BookingSessionService {
  private readonly document = inject(DOCUMENT);
  private readonly sessionState = signal<BookingSessionState>(
    this.createEmptyState(this.resolveInitialSalonSlug())
  );

  readonly state = this.sessionState.asReadonly();

  get salonSlug(): string | null {
    return this.sessionState().salonSlug;
  }

  setActiveCategoryId(categoryId: string | null): void {
    if (categoryId === this.sessionState().activeCategoryId) {
      return;
    }

    this.sessionState.update(state => ({
      ...state,
      activeCategoryId: categoryId
    }));
  }

  setSalonSlug(salonSlug: string | null): void {
    const normalizedSlug = salonSlug?.trim().toLowerCase() || null;
    if (normalizedSlug === this.salonSlug) {
      return;
    }

    this.sessionState.set(this.createEmptyState(normalizedSlug));
  }

  setSelectedServiceIds(serviceIds: readonly string[]): void {
    const selectedServiceIds = [...new Set(serviceIds)];
    const current = this.sessionState();
    const selectionChanged =
      current.selectedServiceIds.length !== selectedServiceIds.length ||
      current.selectedServiceIds.some((id, index) => id !== selectedServiceIds[index]);

    if (!selectionChanged) {
      return;
    }

    this.sessionState.update(state => ({
      ...state,
      selectedServiceIds,
      selectedEmployeeId: null,
      selectedDate: null,
      selectedStartAt: null
    }));
  }

  setSelectedEmployeeId(employeeId: string | null): void {
    if (employeeId === this.sessionState().selectedEmployeeId) {
      return;
    }

    this.sessionState.update(state => ({
      ...state,
      selectedEmployeeId: employeeId,
      selectedDate: null,
      selectedStartAt: null
    }));
  }

  setSelectedDate(date: string | null): void {
    if (date === this.sessionState().selectedDate) {
      return;
    }

    this.sessionState.update(state => ({
      ...state,
      selectedDate: date,
      selectedStartAt: null
    }));
  }

  setSelectedStartAt(startAt: string | null): void {
    this.sessionState.update(state => ({
      ...state,
      selectedStartAt: startAt
    }));
  }

  setCustomerDetails(customerDetails: BookingCustomerDetails | null): void {
    this.sessionState.update(state => ({
      ...state,
      customerDetails: customerDetails ? { ...customerDetails } : null
    }));
  }

  goBackTo(step: BookingStep): void {
    this.sessionState.update(state => {
      switch (step) {
        case 'services':
          return {
            ...state,
            selectedEmployeeId: null,
            selectedDate: null,
            selectedStartAt: null
          };
        case 'employee':
          return {
            ...state,
            selectedDate: null,
            selectedStartAt: null
          };
        case 'date':
          return {
            ...state,
            selectedStartAt: null
          };
        case 'customer':
          return state;
      }
    });
  }

  resetBooking(): void {
    this.sessionState.set(this.createEmptyState(this.salonSlug));
  }

  private createEmptyState(salonSlug: string | null): BookingSessionState {
    return {
      salonSlug,
      activeCategoryId: null,
      selectedServiceIds: [],
      selectedEmployeeId: null,
      selectedDate: null,
      selectedStartAt: null,
      customerDetails: null
    };
  }

  private resolveInitialSalonSlug(): string | null {
    const location = this.document.defaultView?.location;
    if (!location) {
      return null;
    }

    const hostname = location.hostname.toLowerCase();
    const domainSuffix = '.salonsaas.com';

    if (hostname.endsWith(domainSuffix)) {
      const subdomain = hostname.slice(0, -domainSuffix.length);
      if (subdomain && !subdomain.includes('.') && subdomain !== 'www') {
        return subdomain;
      }
    }

    const isLocalHost =
      hostname === 'localhost' ||
      hostname === '127.0.0.1' ||
      hostname === '[::1]' ||
      hostname.endsWith('.localhost');

    if (!isLocalHost) {
      return null;
    }

    return new URLSearchParams(location.search)
      .get('salonSlug')
      ?.trim()
      .toLowerCase() || null;
  }
}
