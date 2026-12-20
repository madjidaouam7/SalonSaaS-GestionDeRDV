import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { forkJoin } from 'rxjs';
import { finalize } from 'rxjs/operators';

import { BookingHeaderComponent } from '../../components/booking-header/booking-header.component';
import { PublicEmployeeResponse } from '../../models/public-booking.models';
import { BookingSessionService } from '../../services/booking-session.service';
import { PublicBookingService } from '../../services/public-booking.service';

@Component({
  selector: 'app-employee-selection',
  standalone: true,
  imports: [BookingHeaderComponent],
  templateUrl: './employee-selection.component.html',
  styleUrl: './employee-selection.component.scss'
})
export class EmployeeSelectionComponent implements OnInit {
  private readonly publicBookingService = inject(PublicBookingService);
  private readonly bookingSession = inject(BookingSessionService);
  private readonly router = inject(Router);

  readonly employees = signal<PublicEmployeeResponse[]>([]);
  readonly unavailablePhotoIds = signal<ReadonlySet<string>>(new Set());
  readonly isLoading = signal(true);
  readonly errorMessage = signal('');
  readonly hasSelectedServices = computed(
    () => this.bookingSession.state().selectedServiceIds.length > 0
  );
  readonly selectedEmployeeId = computed(
    () => this.bookingSession.state().selectedEmployeeId
  );
  readonly selectedEmployee = computed(() =>
    this.employees().find(employee => employee.id === this.selectedEmployeeId()) ?? null
  );

  ngOnInit(): void {
    this.loadEmployees();
  }

  loadEmployees(): void {
    const serviceIds = this.bookingSession.state().selectedServiceIds;
    this.errorMessage.set('');

    if (serviceIds.length === 0) {
      this.employees.set([]);
      this.bookingSession.setSelectedEmployeeId(null);
      this.isLoading.set(false);
      return;
    }

    this.isLoading.set(true);

    forkJoin(
      serviceIds.map(serviceId =>
        this.publicBookingService.getEmployeesByService(serviceId)
      )
    )
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: responses => {
          const [firstResponse, ...otherResponses] = responses;
          const availableEmployees = (firstResponse?.employees ?? [])
            .filter(employee =>
              otherResponses.every(response =>
                response.employees.some(candidate => candidate.id === employee.id)
              )
            );

          this.employees.set(availableEmployees);
          this.unavailablePhotoIds.set(new Set());

          const selectedEmployeeId = this.bookingSession.state().selectedEmployeeId;
          if (
            selectedEmployeeId &&
            !availableEmployees.some(employee => employee.id === selectedEmployeeId)
          ) {
            this.bookingSession.setSelectedEmployeeId(null);
          }
        },
        error: error => {
          this.employees.set([]);
          this.errorMessage.set(this.getErrorMessage(error));
        }
      });
  }

  selectEmployee(employeeId: string): void {
    this.bookingSession.setSelectedEmployeeId(employeeId);
  }

  markPhotoUnavailable(employeeId: string): void {
    this.unavailablePhotoIds.update(employeeIds => new Set([...employeeIds, employeeId]));
  }

  returnToServices(): void {
    const salonSlug = this.bookingSession.salonSlug;

    if (!salonSlug) {
      return;
    }

    void this.router.navigate(['/salon', salonSlug, 'booking', 'services'], {
      queryParamsHandling: 'preserve'
    });
  }

  continueToDateSelection(): void {
    const employeeId = this.selectedEmployeeId();
    const salonSlug = this.bookingSession.salonSlug;

    if (
      !salonSlug ||
      !employeeId ||
      !this.employees().some(employee => employee.id === employeeId)
    ) {
      return;
    }

    this.bookingSession.setSelectedEmployeeId(employeeId);

    void this.router.navigate(['/salon', salonSlug, 'booking', 'date-time'], {
      queryParamsHandling: 'preserve'
    });
  }

  getFullName(employee: PublicEmployeeResponse): string {
    return [employee.firstName, employee.lastName].filter(Boolean).join(' ');
  }

  getInitials(employee: PublicEmployeeResponse): string {
    return [employee.firstName, employee.lastName]
      .filter((name): name is string => Boolean(name))
      .map(name => name.charAt(0))
      .join('')
      .toUpperCase();
  }

  private getErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 404 || error.status === 409) {
        return "Les employés disponibles pour les prestations sélectionnées ne sont plus accessibles.";
      }

      if (error.status === 0) {
        return 'Impossible de contacter le serveur. Vérifiez votre connexion puis réessayez.';
      }
    }

    return 'Les employés ne peuvent pas être chargés pour le moment.';
  }
}
