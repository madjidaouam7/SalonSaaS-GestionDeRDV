import { HttpErrorResponse } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { finalize, timeout } from 'rxjs';

import { SalonDateTimeService } from '../../../../core/services/salon-date-time.service';
import {
  AppointmentFilters,
  AppointmentResponse,
  AppointmentStatus
} from '../../../appointments/models/appointment.models';
import { AppointmentService } from '../../../appointments/services/appointment.service';
import { EmployeeResponse } from '../../../employees/models/employee.models';
import { EmployeeService } from '../../../employees/services/employee.service';
import { SalonWorkingPeriodResponse } from '../../../salon-working-hours/models/salon-working-period.models';
import { SalonWorkingPeriodService } from '../../../salon-working-hours/services/salon-working-period.service';

interface TimelineTick {
  minutes: number;
  label: string;
}

@Component({
  selector: 'app-overview',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './overview.component.html',
  styleUrl: './overview.component.scss'
})
export class OverviewComponent implements OnInit {
  private readonly appointmentService = inject(AppointmentService);
  private readonly employeeService = inject(EmployeeService);
  private readonly workingPeriodService = inject(SalonWorkingPeriodService);
  private readonly changeDetector = inject(ChangeDetectorRef);
  private readonly salonDateTime = inject(SalonDateTimeService);

  readonly appointmentStatus = AppointmentStatus;

  selectedDate = this.getTodayDate();
  selectedEmployeeId = '';
  selectedStatusFilter: AppointmentStatus | 'all' = AppointmentStatus.Confirmed;
  employees: EmployeeResponse[] = [];
  appointments: AppointmentResponse[] = [];
  workingPeriods: SalonWorkingPeriodResponse[] = [];
  selectedAppointment: AppointmentResponse | null = null;
  photoErrors = new Set<string>();

  isLoadingAppointments = true;
  isLoadingEmployees = true;
  isLoadingWorkingPeriods = true;
  isLoadingDetails = false;
  isUpdatingStatus = false;
  isCancelling = false;

  appointmentsError = '';
  employeesError = '';
  workingPeriodsError = '';
  detailsError = '';
  statusError = '';
  cancellationReason = '';
  successMessage = '';

  private appointmentsRequestId = 0;
  private detailsRequestId = 0;

  ngOnInit(): void {
    this.loadEmployees();
    this.loadWorkingPeriods();
    this.loadAppointments();
  }

  get visibleEmployees(): EmployeeResponse[] {
    if (!this.selectedEmployeeId) {
      return this.employees;
    }

    return this.employees.filter(employee => employee.id === this.selectedEmployeeId);
  }

  get dayAppointmentsCount(): number {
    return this.visibleAppointments.length;
  }

  get visibleAppointments(): AppointmentResponse[] {
    if (this.selectedStatusFilter === 'all') {
      return this.appointments;
    }

    return this.appointments.filter(appointment => appointment.status === this.selectedStatusFilter);
  }

  get dayWorkingPeriods(): SalonWorkingPeriodResponse[] {
    const dayOfWeek = this.salonDateTime.dayOfWeek(this.selectedDate);
    return this.workingPeriods
      .filter(period => Number(period.dayOfWeek) === dayOfWeek)
      .sort((a, b) =>
        this.salonDateTime.timeToMinutes(a.startTime) -
        this.salonDateTime.timeToMinutes(b.startTime)
      );
  }

  get timelineStartMinutes(): number {
    const starts = this.dayWorkingPeriods.map(period =>
      this.salonDateTime.timeToMinutes(period.startTime)
    );
    return starts.length > 0 ? Math.min(...starts) : 0;
  }

  get timelineEndMinutes(): number {
    const ends = this.dayWorkingPeriods.map(period =>
      this.salonDateTime.timeToMinutes(period.endTime)
    );
    return ends.length > 0 ? Math.max(...ends) : 0;
  }

  get timelineHeight(): number {
    return Math.max(0, this.timelineEndMinutes - this.timelineStartMinutes) * 2;
  }

  get timelineTicks(): TimelineTick[] {
    const ticks: TimelineTick[] = [];
    let index = 0;

    for (
      let minutes = this.timelineStartMinutes;
      minutes <= this.timelineEndMinutes;
      minutes += 30, index++
    ) {
      if (index % 2 === 0 || index === 0 || minutes === this.timelineEndMinutes) {
        ticks.push({ minutes, label: this.formatMinutes(minutes) });
      } else {
        ticks.push({ minutes, label: '' });
      }
    }

    return ticks;
  }

  get scheduleGridColumns(): string {
    return `72px repeat(${Math.max(this.visibleEmployees.length, 1)}, minmax(190px, 1fr))`;
  }

  get scheduleMinWidth(): number {
    return 72 + Math.max(this.visibleEmployees.length, 1) * 190;
  }

  loadAppointments(): void {
    const requestId = ++this.appointmentsRequestId;
    this.isLoadingAppointments = true;
    this.appointmentsError = '';

    const nextDate = this.addDays(this.selectedDate, 1);
    const filters: AppointmentFilters = {
      startAt: this.toSalonUtcDateTime(this.selectedDate),
      endAt: this.toSalonUtcDateTime(nextDate)
    };

    if (this.selectedEmployeeId) {
      filters.employeeId = this.selectedEmployeeId;
    }

    this.appointmentService.getAll(filters).pipe(
      timeout({ first: 15_000 }),
      finalize(() => {
        if (requestId === this.appointmentsRequestId) {
          this.isLoadingAppointments = false;
          this.changeDetector.markForCheck();
        }
      })
    ).subscribe({
      next: appointments => {
        if (requestId !== this.appointmentsRequestId) {
          return;
        }

        if (!Array.isArray(appointments) || appointments.some(appointment =>
          !appointment ||
          typeof appointment.id !== 'string' ||
          typeof appointment.customerName !== 'string' ||
          typeof appointment.employeeId !== 'string' ||
          typeof appointment.startAt !== 'string' ||
          typeof appointment.endAt !== 'string' ||
          typeof appointment.totalDurationMinutes !== 'number' ||
          typeof appointment.totalPrice !== 'number' ||
          !Array.isArray(appointment.items) ||
          appointment.items.some(item =>
            !item ||
            typeof item.serviceId !== 'string' ||
            typeof item.serviceName !== 'string' ||
            typeof item.serviceDurationMinutes !== 'number' ||
            typeof item.servicePrice !== 'number'
          )
        )) {
          this.appointments = [];
          this.appointmentsError = 'La réponse des rendez-vous est invalide.';
          return;
        }

        this.appointments = [...appointments].sort(
          (a, b) => this.getAppointmentMinutes(a.startAt) - this.getAppointmentMinutes(b.startAt)
        );
      },
      error: error => {
        if (requestId !== this.appointmentsRequestId) {
          return;
        }

        this.appointments = [];
        this.appointmentsError = this.getErrorMessage(
          error,
          'Impossible de charger les rendez-vous de cette journée.'
        );
      }
    });
  }

  loadEmployees(): void {
    this.isLoadingEmployees = true;
    this.employeesError = '';

    this.employeeService.getAll().pipe(
      timeout({ first: 15_000 }),
      finalize(() => {
        this.isLoadingEmployees = false;
        this.changeDetector.markForCheck();
      })
    ).subscribe({
      next: employees => {
        if (!Array.isArray(employees) || employees.some(employee =>
          !employee ||
          typeof employee.id !== 'string' ||
          typeof employee.firstName !== 'string' ||
          typeof employee.isActive !== 'boolean'
        )) {
          this.employees = [];
          this.employeesError = 'La réponse des employés est invalide.';
          return;
        }

        this.employees = [...employees]
          .filter(employee => employee.isActive)
          .sort((a, b) => this.getEmployeeName(a).localeCompare(this.getEmployeeName(b), 'fr'));
      },
      error: error => {
        this.employees = [];
        this.employeesError = this.getErrorMessage(
          error,
          'Impossible de charger les employés actifs. Vérifiez la connexion puis réessayez.'
        );
      }
    });
  }

  loadWorkingPeriods(): void {
    this.isLoadingWorkingPeriods = true;
    this.workingPeriodsError = '';

    this.workingPeriodService.getAll().pipe(
      timeout({ first: 15_000 }),
      finalize(() => {
        this.isLoadingWorkingPeriods = false;
        this.changeDetector.markForCheck();
      })
    ).subscribe({
      next: response => {
        if (!Array.isArray(response?.workingPeriods) || response.workingPeriods.some(period =>
          !period ||
          typeof period.dayOfWeek !== 'number' ||
          typeof period.startTime !== 'string' ||
          typeof period.endTime !== 'string'
        )) {
          this.workingPeriods = [];
          this.workingPeriodsError = 'La réponse des horaires du salon est invalide.';
          return;
        }

        this.workingPeriods = [...response.workingPeriods];
      },
      error: error => {
        this.workingPeriods = [];
        this.workingPeriodsError = this.getErrorMessage(
          error,
          'Impossible de charger les horaires du salon. Vérifiez la connexion puis réessayez.'
        );
      }
    });
  }

  changeDate(date: string): void {
    if (!date || date === this.selectedDate) {
      return;
    }

    this.selectedDate = date;
    this.successMessage = '';
    this.loadAppointments();
  }

  onDateInputChange(event: Event): void {
    const target = event.target;
    if (target instanceof HTMLInputElement) {
      this.changeDate(target.value);
    }
  }

  moveDate(days: number): void {
    this.changeDate(this.addDays(this.selectedDate, days));
  }

  goToToday(): void {
    this.changeDate(this.getTodayDate());
  }

  selectEmployee(employeeId: string): void {
    if (employeeId === this.selectedEmployeeId) {
      return;
    }

    this.selectedEmployeeId = employeeId;
    this.loadAppointments();
  }

  onEmployeeFilterChange(event: Event): void {
    const target = event.target;
    if (target instanceof HTMLSelectElement) {
      this.selectEmployee(target.value);
    }
  }

  onStatusFilterChange(event: Event): void {
    const target = event.target;
    if (!(target instanceof HTMLSelectElement)) {
      return;
    }

    switch (target.value) {
      case 'all':
        this.selectedStatusFilter = 'all';
        break;
      case String(AppointmentStatus.Confirmed):
        this.selectedStatusFilter = AppointmentStatus.Confirmed;
        break;
      case String(AppointmentStatus.Cancelled):
        this.selectedStatusFilter = AppointmentStatus.Cancelled;
        break;
      case String(AppointmentStatus.NoShow):
        this.selectedStatusFilter = AppointmentStatus.NoShow;
        break;
    }
  }

  getEmployeeName(employee: EmployeeResponse): string {
    return `${employee.firstName} ${employee.lastName ?? ''}`.trim();
  }

  getEmployeeInitials(employee: EmployeeResponse): string {
    return `${employee.firstName.charAt(0)}${employee.lastName?.charAt(0) ?? ''}`.toUpperCase();
  }

  markPhotoUnavailable(employeeId: string): void {
    this.photoErrors = new Set(this.photoErrors).add(employeeId);
  }

  getEmployeeAppointments(employeeId: string): AppointmentResponse[] {
    return this.visibleAppointments.filter(appointment => appointment.employeeId === employeeId);
  }

  getAppointmentTop(appointment: AppointmentResponse): number {
    return (this.getAppointmentMinutes(appointment.startAt) - this.timelineStartMinutes) * 2;
  }

  getAppointmentHeight(appointment: AppointmentResponse): number {
    const duration = this.salonDateTime.elapsedMinutes(
      appointment.startAt,
      appointment.endAt
    ) ?? appointment.totalDurationMinutes;

    return Math.max(0, duration) * 2;
  }

  getAppointmentStatusClass(status: AppointmentStatus): string {
    switch (status) {
      case AppointmentStatus.Confirmed:
        return 'confirmed';
      case AppointmentStatus.Completed:
        return 'completed';
      case AppointmentStatus.Cancelled:
        return 'cancelled';
      case AppointmentStatus.NoShow:
        return 'no-show';
      default:
        return '';
    }
  }

  getStatusLabel(status: AppointmentStatus): string {
    switch (status) {
      case AppointmentStatus.Confirmed:
        return 'Confirmé';
      case AppointmentStatus.Completed:
        return 'Terminé';
      case AppointmentStatus.Cancelled:
        return 'Annulé';
      case AppointmentStatus.NoShow:
        return 'Absent';
      default:
        return 'Inconnu';
    }
  }

  openDetails(appointment: AppointmentResponse): void {
    const requestId = ++this.detailsRequestId;
    this.selectedAppointment = appointment;
    this.isLoadingDetails = true;
    this.isCancelling = false;
    this.cancellationReason = '';
    this.detailsError = '';
    this.statusError = '';

    this.appointmentService.getById(appointment.id).subscribe({
      next: details => {
        if (requestId !== this.detailsRequestId) {
          return;
        }

        this.selectedAppointment = details;
        this.isLoadingDetails = false;
        this.changeDetector.markForCheck();
      },
      error: error => {
        if (requestId !== this.detailsRequestId) {
          return;
        }

        this.detailsError = this.getErrorMessage(error, 'Impossible de charger les détails du rendez-vous.');
        this.isLoadingDetails = false;
        this.changeDetector.markForCheck();
      }
    });
  }

  closeDetails(): void {
    if (this.isUpdatingStatus) {
      return;
    }

    this.detailsRequestId++;
    this.selectedAppointment = null;
    this.isLoadingDetails = false;
    this.isCancelling = false;
    this.cancellationReason = '';
    this.detailsError = '';
    this.statusError = '';
  }

  canChangeStatus(appointment: AppointmentResponse): boolean {
    return appointment.status === AppointmentStatus.Confirmed;
  }

  updateAppointmentStatus(status: AppointmentStatus): void {
    const appointment = this.selectedAppointment;
    if (!appointment || !this.canChangeStatus(appointment) || this.isUpdatingStatus) {
      return;
    }

    if (status === AppointmentStatus.Cancelled) {
      this.isCancelling = true;
      this.statusError = '';
      return;
    }

    this.saveAppointmentStatus(appointment, status);
  }

  confirmCancellation(): void {
    const appointment = this.selectedAppointment;
    if (!appointment || !this.canChangeStatus(appointment) || this.isUpdatingStatus) {
      return;
    }

    this.saveAppointmentStatus(
      appointment,
      AppointmentStatus.Cancelled,
      this.cancellationReason.trim() || null
    );
  }

  formatMinutes(minutes: number): string {
    const normalized = ((minutes % 1440) + 1440) % 1440;
    const hours = Math.floor(normalized / 60);
    const remainingMinutes = normalized % 60;
    return `${String(hours).padStart(2, '0')}:${String(remainingMinutes).padStart(2, '0')}`;
  }

  formatSelectedDate(): string {
    return this.salonDateTime.formatDateKey(this.selectedDate, {
      weekday: 'long',
      day: 'numeric',
      month: 'long',
      year: 'numeric'
    });
  }

  formatAppointmentTime(dateTime: string): string {
    return this.salonDateTime.formatTime(dateTime);
  }

  formatAppointmentDate(dateTime: string): string {
    return this.salonDateTime.formatInstant(dateTime, {
      weekday: 'long',
      day: 'numeric',
      month: 'long',
      year: 'numeric'
    });
  }

  isToday(): boolean {
    return this.selectedDate === this.getTodayDate();
  }

  private saveAppointmentStatus(
    appointment: AppointmentResponse,
    status: AppointmentStatus,
    cancellationReason?: string | null
  ): void {
    this.isUpdatingStatus = true;
    this.statusError = '';
    this.successMessage = '';

    this.appointmentService.changeStatus(appointment.id, {
      status,
      ...(status === AppointmentStatus.Cancelled ? { cancellationReason: cancellationReason ?? null } : {})
    }).subscribe({
      next: response => {
        const updatedAppointment: AppointmentResponse = {
          ...appointment,
          status: response.status,
          cancellationReason: response.cancellationReason,
          cancelledAt: response.cancelledAt
        };
        this.appointments = this.appointments.map(item =>
          item.id === updatedAppointment.id ? updatedAppointment : item
        );
        this.selectedAppointment = updatedAppointment;
        this.isUpdatingStatus = false;
        this.isCancelling = false;
        this.cancellationReason = '';
        this.successMessage = status === AppointmentStatus.Completed
          ? 'Rendez-vous marqué comme terminé.'
          : status === AppointmentStatus.NoShow
            ? 'Rendez-vous marqué comme absent.'
            : 'Rendez-vous annulé.';
        this.changeDetector.markForCheck();
      },
      error: error => {
        this.isUpdatingStatus = false;
        this.statusError = this.getErrorMessage(error, 'Impossible de modifier le statut du rendez-vous.');
        this.changeDetector.markForCheck();
      }
    });
  }

  private getAppointmentMinutes(dateTime: string): number {
    return this.salonDateTime.minutesSinceMidnight(dateTime);
  }

  private getTodayDate(): string {
    return this.salonDateTime.todayDateKey();
  }

  private addDays(date: string, days: number): string {
    return this.salonDateTime.addCalendarDays(date, days);
  }

  private toSalonUtcDateTime(date: string): string {
    return this.salonDateTime.salonLocalDateTimeToUtc(`${date}T00:00:00`);
  }

  private getErrorMessage(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 0) {
        return 'Impossible de contacter le serveur. Vérifiez votre connexion.';
      }

      const body = error.error as { message?: unknown; detail?: unknown; title?: unknown } | null;
      const message = body?.message ?? body?.detail ?? body?.title;
      if (typeof message === 'string') {
        return message;
      }
    }

    return fallback;
  }
}
