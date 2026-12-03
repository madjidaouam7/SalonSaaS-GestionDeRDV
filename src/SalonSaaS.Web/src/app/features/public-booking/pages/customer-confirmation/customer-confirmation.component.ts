import { DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { Router } from '@angular/router';
import { Subscription, forkJoin } from 'rxjs';
import { finalize } from 'rxjs/operators';

import {
  AvailableAppointmentSlotResponse,
  CreatePublicAppointmentRequest,
  CreatePublicAppointmentResponse,
  PublicEmployeeResponse,
  PublicSalonResponse,
  PublicServiceResponse
} from '../../models/public-booking.models';
import {
  BookingCustomerDetails,
  BookingSessionService
} from '../../services/booking-session.service';
import { PublicBookingService } from '../../services/public-booking.service';

interface AppointmentSummary {
  salon: PublicSalonResponse;
  services: PublicServiceResponse[];
  employee: PublicEmployeeResponse;
  date: string;
  startAt: string;
  endAt: string;
  totalPrice: number;
  totalDurationMinutes: number;
}

interface AppointmentConfirmation {
  salonName: string;
  serviceNames: string[];
  employeeName: string;
  date: string;
  startAt: string;
  endAt: string;
  totalPrice: number;
  reference: string | null;
}

type CustomerField = 'firstName' | 'lastName' | 'phoneNumber' | 'email' | 'note';

const BOOKING_TIME_ZONE = 'Africa/Algiers';

@Component({
  selector: 'app-customer-confirmation',
  standalone: true,
  imports: [DecimalPipe, ReactiveFormsModule],
  templateUrl: './customer-confirmation.component.html',
  styleUrl: './customer-confirmation.component.scss'
})
export class CustomerConfirmationComponent implements OnInit, OnDestroy {
  private readonly publicBookingService = inject(PublicBookingService);
  private readonly bookingSession = inject(BookingSessionService);
  private readonly router = inject(Router);
  private readonly subscriptions = new Subscription();

  readonly summary = signal<AppointmentSummary | null>(null);
  readonly confirmation = signal<AppointmentConfirmation | null>(null);
  readonly isLoadingSummary = signal(true);
  readonly isSubmitting = signal(false);
  readonly summaryError = signal('');
  readonly submissionError = signal('');
  readonly bookingConflict = signal(false);
  readonly submitted = signal(false);

  readonly form = new FormGroup({
    firstName: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(100)]
    }),
    lastName: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(100)]
    }),
    phoneNumber: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(20)]
    }),
    email: new FormControl('', {
      nonNullable: true,
      validators: [Validators.email, Validators.maxLength(254)]
    }),
    note: new FormControl('', {
      nonNullable: true,
      validators: [Validators.maxLength(1000)]
    })
  });

  ngOnInit(): void {
    this.restoreCustomerDetails();
    this.subscriptions.add(
      this.form.valueChanges.subscribe(() => this.saveCustomerDetails())
    );
    this.loadAppointmentSummary();
  }

  ngOnDestroy(): void {
    this.subscriptions.unsubscribe();
  }

  loadAppointmentSummary(): void {
    this.isLoadingSummary.set(true);
    this.summaryError.set('');
    this.summary.set(null);

    const session = this.bookingSession.state();
    const employeeId = session.selectedEmployeeId;
    const date = session.selectedDate;
    const startAt = session.selectedStartAt;
    const salonSlug = session.salonSlug;

    if (
      !salonSlug ||
      session.selectedServiceIds.length === 0 ||
      !employeeId ||
      !date ||
      !startAt
    ) {
      this.summaryError.set(
        'Votre sélection est incomplète. Revenez aux disponibilités pour reprendre votre réservation.'
      );
      this.isLoadingSummary.set(false);
      return;
    }

    forkJoin({
      salon: this.publicBookingService.getSalonBySlug(salonSlug),
      services: this.publicBookingService.getServices(),
      employees: this.publicBookingService.getEmployees(),
      slots: this.publicBookingService.getAvailableSlots(
        employeeId,
        session.selectedServiceIds,
        date
      )
    })
      .pipe(finalize(() => this.isLoadingSummary.set(false)))
      .subscribe({
        next: ({ salon, services, employees, slots }) => {
          const selectedServices = session.selectedServiceIds
            .map(serviceId => services.find(service => service.id === serviceId))
            .filter((service): service is PublicServiceResponse => service !== undefined);
          const employee = employees.find(candidate => candidate.id === employeeId);
          const selectedSlot = slots.find(slot => slot.startAt === startAt && slot.isAvailable);

          if (
            selectedServices.length !== session.selectedServiceIds.length ||
            !employee ||
            !selectedSlot
          ) {
            this.summaryError.set(
              'Une sélection n’est plus disponible. Retournez au calendrier pour vérifier votre rendez-vous.'
            );
            this.invalidateSelectedAvailability(session);
            return;
          }

          this.summary.set({
            salon,
            services: selectedServices,
            employee,
            date,
            startAt: selectedSlot.startAt,
            endAt: selectedSlot.endAt,
            totalPrice: selectedServices.reduce((total, service) => total + service.price, 0),
            totalDurationMinutes: selectedServices.reduce(
              (total, service) => total + service.durationMinutes,
              0
            )
          });
        },
        error: error => {
          this.summaryError.set(this.getSummaryErrorMessage(error));
        }
      });
  }

  getFieldError(field: CustomerField): string {
    const control = this.form.controls[field];
    if (!control.touched && !this.submitted()) {
      return '';
    }

    if (control.hasError('required') || control.hasError('pattern')) {
      switch (field) {
        case 'firstName':
          return 'Le prénom est obligatoire.';
        case 'lastName':
          return 'Le nom est obligatoire.';
        case 'phoneNumber':
          return 'Le numéro de téléphone est obligatoire.';
        default:
          return 'Ce champ est obligatoire.';
      }
    }

    if (control.hasError('email')) {
      return 'Saisissez une adresse e-mail valide.';
    }

    if (control.hasError('maxlength')) {
      switch (field) {
        case 'firstName':
        case 'lastName':
          return 'Ce champ ne doit pas dépasser 100 caractères.';
        case 'phoneNumber':
          return 'Le numéro ne doit pas dépasser 20 caractères.';
        case 'email':
          return 'L’adresse e-mail ne doit pas dépasser 254 caractères.';
        case 'note':
          return 'La note ne doit pas dépasser 1000 caractères.';
      }
    }

    return '';
  }

  confirmAppointment(): void {
    this.submitted.set(true);
    this.submissionError.set('');
    this.form.markAllAsTouched();

    const summary = this.summary();
    const session = this.bookingSession.state();
    const employeeId = session.selectedEmployeeId;
    const date = session.selectedDate;
    const selectedStartAt = session.selectedStartAt;

    if (
      this.form.invalid ||
      this.isSubmitting() ||
      this.bookingConflict() ||
      !summary ||
      !session.salonSlug ||
      session.selectedServiceIds.length === 0 ||
      !employeeId ||
      !date ||
      !selectedStartAt
    ) {
      return;
    }

    const customer = this.getNormalizedCustomerDetails();
    this.bookingSession.setCustomerDetails(customer);

    const request: CreatePublicAppointmentRequest = {
      employeeId,
      serviceIds: [...session.selectedServiceIds],
      startAt: this.toAlgeriaLocalDateTime(selectedStartAt),
      firstName: customer.firstName,
      lastName: customer.lastName,
      phoneNumber: customer.phoneNumber,
      email: customer.email,
      note: customer.note,
      isPublic: true
    };

    this.isSubmitting.set(true);
    this.publicBookingService.createPublicAppointment(request)
      .pipe(finalize(() => this.isSubmitting.set(false)))
      .subscribe({
        next: response => {
          this.invalidateSelectedAvailability(session);
          this.showConfirmation(response, summary, date);
        },
        error: error => this.handleSubmissionError(error, session)
      });
  }

  returnToCalendar(): void {
    void this.router.navigate(['/booking/date-time'], {
      queryParamsHandling: 'preserve'
    });
  }

  returnToRequiredStep(): void {
    const state = this.bookingSession.state();
    const path = state.selectedServiceIds.length === 0
      ? '/booking/services'
      : !state.selectedEmployeeId
        ? '/booking/barber'
        : '/booking/date-time';

    void this.router.navigate([path], { queryParamsHandling: 'preserve' });
  }

  getEmployeeName(employee: PublicEmployeeResponse): string {
    return [employee.firstName, employee.lastName].filter(Boolean).join(' ');
  }

  formatDate(date: string): string {
    const [year, month, day] = date.split('-').map(Number);
    return new Intl.DateTimeFormat('fr-FR', {
      weekday: 'long',
      day: 'numeric',
      month: 'long',
      year: 'numeric',
      timeZone: BOOKING_TIME_ZONE
    }).format(new Date(Date.UTC(year, month - 1, day, 12)));
  }

  formatTime(dateTime: string): string {
    return new Intl.DateTimeFormat('fr-FR', {
      hour: '2-digit',
      minute: '2-digit',
      timeZone: BOOKING_TIME_ZONE
    }).format(new Date(dateTime));
  }

  formatDuration(minutes: number): string {
    const hours = Math.floor(minutes / 60);
    const remainingMinutes = minutes % 60;

    if (hours > 0 && remainingMinutes > 0) {
      return `${hours} h ${remainingMinutes} min`;
    }

    return hours > 0 ? `${hours} h` : `${remainingMinutes} min`;
  }

  private restoreCustomerDetails(): void {
    const customer = this.bookingSession.state().customerDetails;
    if (!customer) {
      return;
    }

    this.form.patchValue({
      firstName: customer.firstName,
      lastName: customer.lastName,
      phoneNumber: customer.phoneNumber,
      email: customer.email ?? '',
      note: customer.note ?? ''
    }, { emitEvent: false });
  }

  private saveCustomerDetails(): void {
    const values = this.form.getRawValue();
    this.bookingSession.setCustomerDetails({
      firstName: values.firstName,
      lastName: values.lastName,
      phoneNumber: values.phoneNumber,
      email: values.email.trim() || null,
      note: values.note.trim() || null
    });
  }

  private getNormalizedCustomerDetails(): BookingCustomerDetails {
    const values = this.form.getRawValue();
    return {
      firstName: values.firstName.trim(),
      lastName: values.lastName.trim(),
      phoneNumber: values.phoneNumber.trim(),
      email: values.email.trim() || null,
      note: values.note.trim() || null
    };
  }

  private showConfirmation(
    response: CreatePublicAppointmentResponse,
    summary: AppointmentSummary,
    date: string
  ): void {
    this.confirmation.set({
      salonName: summary.salon.name,
      serviceNames: summary.services.map(service => service.name),
      employeeName: response.employeeName || this.getEmployeeName(summary.employee),
      date,
      startAt: response.startAt,
      endAt: response.endAt,
      totalPrice: response.totalPrice,
      reference: response.id || null
    });
    this.form.reset({
      firstName: '',
      lastName: '',
      phoneNumber: '',
      email: '',
      note: ''
    }, { emitEvent: false });
    this.bookingSession.resetBooking();
  }

  private handleSubmissionError(error: unknown, session: {
    salonSlug: string | null;
    selectedEmployeeId: string | null;
    selectedServiceIds: readonly string[];
    selectedDate: string | null;
  }): void {
    if (error instanceof HttpErrorResponse && error.status === 409) {
      this.bookingConflict.set(true);
      this.submissionError.set(
        this.getConflictMessage(this.getProblemDetail(error.error))
      );
      this.invalidateSelectedAvailability(session);
      return;
    }

    this.submissionError.set(this.getSubmissionErrorMessage(error));
  }

  private invalidateSelectedAvailability(session: {
    salonSlug: string | null;
    selectedEmployeeId: string | null;
    selectedServiceIds: readonly string[];
    selectedDate: string | null;
  }): void {
    if (
      session.salonSlug &&
      session.selectedEmployeeId &&
      session.selectedDate
    ) {
      this.publicBookingService.invalidateAvailableSlots(
        session.salonSlug,
        session.selectedEmployeeId,
        session.selectedServiceIds,
        session.selectedDate
      );
    }
  }

  private getSummaryErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse && error.status === 0) {
      return 'Impossible de contacter le serveur. Vérifiez votre connexion puis réessayez.';
    }

    return 'Le récapitulatif du rendez-vous ne peut pas être chargé. Réessayez ou revenez au calendrier.';
  }

  private getSubmissionErrorMessage(error: unknown): string {
    if (!(error instanceof HttpErrorResponse)) {
      return 'Une erreur inattendue est survenue. Votre rendez-vous n’a pas été confirmé.';
    }

    if (error.status === 0) {
      return 'Impossible de contacter le serveur. Vérifiez votre connexion puis réessayez.';
    }

    if (error.status === 400) {
      return this.getFirstValidationError(error.error) ??
        'Certaines informations sont invalides. Vérifiez les champs puis réessayez.';
    }

    if (error.status >= 500) {
      return 'Le serveur rencontre un problème. Votre rendez-vous n’a pas été confirmé. Réessayez plus tard.';
    }

    if (error.status === 404) {
      return 'Le salon, le barbier ou une prestation n’est plus disponible. Vérifiez votre sélection.';
    }

    return 'Votre rendez-vous n’a pas pu être confirmé. Vérifiez les informations puis réessayez.';
  }

  private getConflictMessage(detail: string | null): string {
    const normalizedDetail = detail?.toLocaleLowerCase('fr-FR') ?? '';
    if (
      normalizedDetail.includes('créneau') &&
      (normalizedDetail.includes('disponible') || normalizedDetail.includes('overlap'))
    ) {
      return 'Ce créneau vient d’être réservé ou n’est plus disponible. Retournez au calendrier pour en choisir un autre.';
    }

    return detail
      ? `La réservation n’a pas pu être confirmée : ${detail} Vous pouvez vérifier les disponibilités dans le calendrier.`
      : 'La réservation n’a pas pu être confirmée car les disponibilités ont changé. Retournez au calendrier pour vérifier le créneau.';
  }

  private getFirstValidationError(body: unknown): string | null {
    if (!this.isRecord(body)) {
      return null;
    }

    const errors = body['errors'];
    if (!this.isRecord(errors)) {
      return this.getProblemDetail(body);
    }

    for (const messages of Object.values(errors)) {
      if (Array.isArray(messages)) {
        const firstMessage = messages.find(
          (message): message is string => typeof message === 'string'
        );
        if (firstMessage) {
          return firstMessage;
        }
      }
    }

    return this.getProblemDetail(body);
  }

  private getProblemDetail(body: unknown): string | null {
    if (typeof body === 'string') {
      return body;
    }

    if (this.isRecord(body)) {
      const detail = body['detail'];
      return typeof detail === 'string' ? detail : null;
    }

    return null;
  }

  private isRecord(value: unknown): value is Record<string, unknown> {
    return typeof value === 'object' && value !== null;
  }

  private toAlgeriaLocalDateTime(utcStartAt: string): string {
    const parts = new Intl.DateTimeFormat('en-CA', {
      timeZone: BOOKING_TIME_ZONE,
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit',
      hourCycle: 'h23'
    }).formatToParts(new Date(utcStartAt));
    const values = Object.fromEntries(parts.map(part => [part.type, part.value]));

    // The public create handler interprets StartAt as local Africa/Algiers time.
    return `${values['year']}-${values['month']}-${values['day']}T${values['hour']}:${values['minute']}:${values['second']}`;
  }
}
