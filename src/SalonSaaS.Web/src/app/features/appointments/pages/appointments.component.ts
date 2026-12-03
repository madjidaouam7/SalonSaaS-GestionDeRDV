import { HttpClient, HttpErrorResponse, HttpHeaders, HttpParams } from '@angular/common/http';
import {
    ChangeDetectorRef,
    Component,
    OnInit,
    inject
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { forkJoin } from 'rxjs';

import {
    AppointmentFilters,
    AppointmentResponse,
    AppointmentStatus,
    ChangeAppointmentStatusRequest,
    CreateAppointmentRequest
} from '../models/appointment.models';
import { AppointmentService } from '../services/appointment.service';
import {
    EmployeeResponse
} from '../../employees/models/employee.models';
import { EmployeeService } from '../../employees/services/employee.service';
import { ServiceResponse } from '../../services/models/service.models';
import { ServiceService } from '../../services/services/service.service';
import { SalonService } from '../../salons/services/salon.service';

type AppointmentQuickFilter = 'all' | 'today' | 'tomorrow' | 'week';

interface AvailableAppointmentSlot {
    startAt: string;
    endAt: string;
    isAvailable: boolean;
}

interface EmployeesByServiceLookupResponse {
    employees: { id: string }[];
}

@Component({
    selector: 'app-appointments',
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule],
    templateUrl: './appointments.component.html',
    styleUrl: './appointments.component.scss'
})
export class AppointmentsComponent implements OnInit {
    private readonly appointmentService = inject(AppointmentService);
    private readonly employeeService = inject(EmployeeService);
    private readonly serviceService = inject(ServiceService);
    private readonly salonService = inject(SalonService);
    private readonly http = inject(HttpClient);
    private readonly formBuilder = inject(FormBuilder);
    private readonly cdr = inject(ChangeDetectorRef);

    readonly appointmentStatus = AppointmentStatus;

    readonly filtersForm = this.formBuilder.nonNullable.group({
        startDate: [''],
        endDate: [''],
        employeeId: [''],
        status: ['all']
    });

    readonly createForm = this.formBuilder.nonNullable.group({
        employeeId: ['', Validators.required],
        serviceIds: this.formBuilder.nonNullable.control<string[]>([], Validators.required),
        date: ['', Validators.required],
        slotStartAt: ['', Validators.required],
        firstName: ['', [Validators.required, Validators.maxLength(100)]],
        lastName: ['', [Validators.required, Validators.maxLength(100)]],
        phoneNumber: ['', [Validators.required, Validators.maxLength(30)]],
        email: ['', [Validators.email, Validators.maxLength(150)]],
        note: ['', Validators.maxLength(1000)]
    });

    readonly cancellationForm = this.formBuilder.nonNullable.group({
        cancellationReason: ['', Validators.maxLength(300)]
    });

    appointments: AppointmentResponse[] = [];
    activeEmployees: EmployeeResponse[] = [];
    activeServices: ServiceResponse[] = [];
    compatibleServices: ServiceResponse[] = [];
    availableSlots: AvailableAppointmentSlot[] = [];

    isLoading = true;
    isLoadingEmployees = true;
    isLoadingServices = true;
    isLoadingDetails = false;
    isLoadingCompatibleServices = false;
    isLoadingSlots = false;
    isSubmitting = false;
    isUpdatingStatus = false;

    isDetailsModalOpen = false;
    isCreateModalOpen = false;
    isCancellationModalOpen = false;

    selectedAppointment: AppointmentResponse | null = null;
    appointmentToCancel: AppointmentResponse | null = null;
    quickFilter: AppointmentQuickFilter = 'all';
    salonSlug: string | null = null;

    errorMessage = '';
    employeesErrorMessage = '';
    servicesErrorMessage = '';
    detailsErrorMessage = '';
    createErrorMessage = '';
    slotsErrorMessage = '';
    statusErrorMessage = '';
    cancellationErrorMessage = '';
    successMessage = '';

    private slotRequestKey: string | null = null;

    ngOnInit(): void {
        this.loadAppointments();
        this.loadEmployees();
        this.loadServices();
    }

    get selectedServices(): ServiceResponse[] {
        const selectedIds = this.createForm.controls.serviceIds.value;
        return this.compatibleServices.filter(service => selectedIds.includes(service.id));
    }

    get selectedServicesTotalPrice(): number {
        return this.selectedServices.reduce((total, service) => total + service.price, 0);
    }

    get selectedServicesTotalDuration(): number {
        return this.selectedServices.reduce(
            (total, service) => total + service.durationMinutes,
            0
        );
    }

    get appointmentsTodayCount(): number {
        const today = this.getSalonCalendarDate();
        return this.appointments.filter(
            appointment => this.getAppointmentSalonDateTime(appointment.startAt).slice(0, 10) === today
        ).length;
    }

    get upcomingAppointmentsCount(): number {
        const now = this.getSalonCurrentDateTime();
        return this.appointments.filter(
            appointment =>
                appointment.status === AppointmentStatus.Confirmed &&
                this.getAppointmentSalonDateTime(appointment.startAt) >= now
        ).length;
    }

    get completedAppointmentsCount(): number {
        return this.appointments.filter(
            appointment => appointment.status === AppointmentStatus.Completed
        ).length;
    }

    getErrorMessage(
        error: unknown,
        fallback: string
    ): string {
        if (!(error instanceof HttpErrorResponse)) {
            return fallback;
        }

        if (error.status === 0) {
            return 'Impossible de contacter le serveur. Vérifiez votre connexion.';
        }

        const body = this.asErrorBody(error.error);
        const apiMessage = body?.message ?? body?.detail ?? body?.title;

        if (typeof apiMessage === 'string') {
            return apiMessage;
        }

        if (body?.errors) {
            const firstValidationError = Object.values(body.errors)
                .flat()
                .find(message => typeof message === 'string');

            if (firstValidationError) {
                return firstValidationError;
            }
        }

        return fallback;
    }

    loadAppointments(filters: AppointmentFilters = this.getCurrentFilters()): void {
        this.isLoading = true;
        this.errorMessage = '';

        this.appointmentService.getAll(filters).subscribe({
            next: appointments => {
                this.appointments = [...appointments].sort(
                    (a, b) => a.startAt.localeCompare(b.startAt)
                );
                this.isLoading = false;
                this.cdr.markForCheck();
            },
            error: (error: unknown) => {
                this.isLoading = false;
                this.errorMessage = this.getErrorMessage(
                    error,
                    'Impossible de charger les rendez-vous.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    loadEmployees(): void {
        this.isLoadingEmployees = true;
        this.employeesErrorMessage = '';

        this.employeeService.getAll().subscribe({
            next: employees => {
                this.activeEmployees = [...employees]
                    .filter(employee => employee.isActive)
                    .sort((a, b) => this.getEmployeeName(a).localeCompare(
                        this.getEmployeeName(b),
                        'fr'
                    ));
                this.isLoadingEmployees = false;
                this.cdr.markForCheck();
            },
            error: (error: unknown) => {
                this.isLoadingEmployees = false;
                this.employeesErrorMessage = this.getErrorMessage(
                    error,
                    'Impossible de charger les employés.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    loadServices(): void {
        this.isLoadingServices = true;
        this.servicesErrorMessage = '';

        this.serviceService.getAll().subscribe({
            next: services => {
                this.activeServices = [...services]
                    .filter(service => service.isActive)
                    .sort((a, b) => a.name.localeCompare(b.name, 'fr'));
                this.isLoadingServices = false;
                const employeeId = this.createForm.controls.employeeId.value;
                if (this.isCreateModalOpen && employeeId) {
                    this.loadCompatibleServices(employeeId);
                }
                this.cdr.markForCheck();
            },
            error: (error: unknown) => {
                this.isLoadingServices = false;
                this.servicesErrorMessage = this.getErrorMessage(
                    error,
                    'Impossible de charger les prestations.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    applyFilters(): void {
        const { startDate, endDate } = this.filtersForm.getRawValue();
        if (startDate && endDate && endDate < startDate) {
            this.errorMessage = 'La date de fin doit être égale ou postérieure à la date de début.';
            return;
        }

        this.quickFilter = 'all';
        this.loadAppointments();
    }

    resetFilters(): void {
        this.filtersForm.reset({
            startDate: '',
            endDate: '',
            employeeId: '',
            status: 'all'
        });
        this.quickFilter = 'all';
        this.loadAppointments({});
    }

    applyQuickFilter(filter: AppointmentQuickFilter): void {
        this.quickFilter = filter;

        if (filter === 'all') {
            this.filtersForm.reset({
                startDate: '',
                endDate: '',
                employeeId: '',
                status: 'all'
            });
            this.loadAppointments({});
            return;
        }

        const today = this.getSalonCalendarDate();
        const startDate = filter === 'tomorrow'
            ? this.addCalendarDays(today, 1)
            : filter === 'week'
                ? this.getStartOfCurrentWeek(today)
                : today;
        const endDate = filter === 'week'
            ? this.getEndOfCurrentWeek(today)
            : startDate;

        this.filtersForm.reset({
            startDate,
            endDate,
            employeeId: '',
            status: 'all'
        });
        this.loadAppointments(this.buildDateFilters(startDate, endDate));
    }

    openDetails(appointment: AppointmentResponse): void {
        this.selectedAppointment = appointment;
        this.isDetailsModalOpen = true;
        this.isLoadingDetails = true;
        this.detailsErrorMessage = '';

        this.appointmentService.getById(appointment.id).subscribe({
            next: details => {
                if (!this.isDetailsModalOpen ||
                    this.selectedAppointment?.id !== appointment.id) {
                    return;
                }

                this.selectedAppointment = details;
                this.isLoadingDetails = false;
                this.cdr.markForCheck();
            },
            error: (error: unknown) => {
                if (this.selectedAppointment?.id !== appointment.id) {
                    return;
                }

                this.isLoadingDetails = false;
                this.detailsErrorMessage = this.getErrorMessage(
                    error,
                    'Impossible de charger les détails du rendez-vous.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    closeDetails(): void {
        if (this.isUpdatingStatus) {
            return;
        }

        this.isDetailsModalOpen = false;
        this.selectedAppointment = null;
        this.detailsErrorMessage = '';
        this.statusErrorMessage = '';
    }

    openCreateModal(): void {
        this.createForm.reset({
            employeeId: '',
            serviceIds: [],
            date: '',
            slotStartAt: '',
            firstName: '',
            lastName: '',
            phoneNumber: '',
            email: '',
            note: ''
        });
        this.compatibleServices = [];
        this.availableSlots = [];
        this.slotRequestKey = null;
        this.isLoadingSlots = false;
        this.createErrorMessage = '';
        this.slotsErrorMessage = '';
        this.isCreateModalOpen = true;

        this.salonService.getMySalon().subscribe({
            next: salon => {
                this.salonSlug = salon.slug;
                this.loadAvailableSlots();
                this.cdr.markForCheck();
            },
            error: (error: unknown) => {
                this.createErrorMessage = this.getErrorMessage(
                    error,
                    'Impossible de récupérer les informations du salon nécessaires aux disponibilités.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    closeCreateModal(): void {
        if (this.isSubmitting) {
            return;
        }

        this.isCreateModalOpen = false;
        this.slotRequestKey = null;
        this.isLoadingSlots = false;
        this.createErrorMessage = '';
        this.slotsErrorMessage = '';
    }

    selectBookingEmployee(employeeId: string): void {
        if (this.isSubmitting) {
            return;
        }

        this.createForm.patchValue({
            employeeId,
            serviceIds: [],
            slotStartAt: ''
        });
        this.compatibleServices = [];
        this.availableSlots = [];
        this.slotRequestKey = null;
        this.isLoadingSlots = false;
        this.slotsErrorMessage = '';
        this.createErrorMessage = '';

        if (!employeeId) {
            return;
        }

        this.loadCompatibleServices(employeeId);
    }

    toggleBookingService(serviceId: string): void {
        if (this.isSubmitting) {
            return;
        }

        const selectedIds = this.createForm.controls.serviceIds.value;
        const serviceIds = selectedIds.includes(serviceId)
            ? selectedIds.filter(id => id !== serviceId)
            : [...selectedIds, serviceId];

        this.createForm.controls.serviceIds.setValue(serviceIds);
        this.createForm.controls.serviceIds.markAsTouched();
        this.createForm.controls.slotStartAt.setValue('');
        this.loadAvailableSlots();
    }

    onBookingDateChange(): void {
        if (this.isSubmitting) {
            return;
        }

        this.createForm.controls.slotStartAt.setValue('');
        this.loadAvailableSlots();
    }

    isBookingServiceSelected(serviceId: string): boolean {
        return this.createForm.controls.serviceIds.value.includes(serviceId);
    }

    selectAvailableSlot(slot: AvailableAppointmentSlot): void {
        if (!slot.isAvailable || this.isSubmitting) {
            return;
        }

        this.createForm.controls.slotStartAt.setValue(slot.startAt);
        this.createForm.controls.slotStartAt.markAsTouched();
    }

    createAppointment(): void {
        this.createForm.markAllAsTouched();

        if (this.createForm.invalid || this.isSubmitting) {
            return;
        }

        const values = this.createForm.getRawValue();
        const request: CreateAppointmentRequest = {
            employeeId: values.employeeId,
            serviceIds: [...values.serviceIds],
            startAt: values.slotStartAt,
            firstName: values.firstName.trim(),
            lastName: values.lastName.trim(),
            phoneNumber: values.phoneNumber.trim(),
            email: values.email.trim() || null,
            note: values.note.trim() || null,
            isPublic: false
        };

        if (!request.firstName || !request.lastName || !request.phoneNumber) {
            this.createErrorMessage = 'Veuillez renseigner le prénom, le nom et le téléphone du client.';
            this.cdr.markForCheck();
            return;
        }

        this.isSubmitting = true;
        this.createErrorMessage = '';
        this.successMessage = '';

        this.appointmentService.create(request).subscribe({
            next: () => {
                this.isSubmitting = false;
                this.isCreateModalOpen = false;
                this.successMessage = 'Le rendez-vous a été créé avec succès.';
                this.loadAppointments();
                this.cdr.markForCheck();
            },
            error: (error: unknown) => {
                this.isSubmitting = false;
                this.createErrorMessage = this.getErrorMessage(
                    error,
                    'Impossible de créer le rendez-vous.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    markAppointmentCompleted(appointment: AppointmentResponse): void {
        this.changeAppointmentStatus(appointment, AppointmentStatus.Completed);
    }

    markAppointmentNoShow(appointment: AppointmentResponse): void {
        this.changeAppointmentStatus(appointment, AppointmentStatus.NoShow);
    }

    requestCancellation(appointment: AppointmentResponse): void {
        if (appointment.status !== AppointmentStatus.Confirmed) {
            return;
        }

        this.appointmentToCancel = appointment;
        this.cancellationForm.reset({ cancellationReason: '' });
        this.cancellationErrorMessage = '';
        this.isCancellationModalOpen = true;
    }

    closeCancellation(): void {
        if (this.isUpdatingStatus) {
            return;
        }

        this.isCancellationModalOpen = false;
        this.appointmentToCancel = null;
        this.cancellationErrorMessage = '';
    }

    confirmCancellation(): void {
        const appointment = this.appointmentToCancel;

        if (!appointment || this.isUpdatingStatus) {
            return;
        }

        this.cancellationForm.markAllAsTouched();
        if (this.cancellationForm.invalid) {
            return;
        }

        const reason = this.cancellationForm.controls.cancellationReason.value.trim();
        this.changeAppointmentStatus(
            appointment,
            AppointmentStatus.Cancelled,
            reason || null
        );
    }

    canChangeStatus(appointment: AppointmentResponse): boolean {
        return appointment.status === AppointmentStatus.Confirmed;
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
        }
    }

    getEmployeeName(employee: EmployeeResponse): string {
        return `${employee.firstName} ${employee.lastName ?? ''}`.trim();
    }

    formatTime(dateTime: string): string {
        return dateTime.slice(11, 16);
    }

    dismissSuccessMessage(): void {
        this.successMessage = '';
    }

    private getCurrentFilters(): AppointmentFilters {
        const values = this.filtersForm.getRawValue();

        const filters: AppointmentFilters = {
            ...this.buildDateFilters(values.startDate, values.endDate)
        };

        if (values.employeeId) {
            filters.employeeId = values.employeeId;
        }

        if (values.status !== 'all') {
            const status = Number(values.status);
            if (Object.values(AppointmentStatus).includes(status)) {
                filters.status = status as AppointmentStatus;
            }
        }

        return filters;
    }

    private buildDateFilters(startDate: string, endDate: string): AppointmentFilters {
        const filters: AppointmentFilters = {};

        if (startDate) {
            filters.startAt = `${startDate}T00:00:00`;
        }

        if (endDate) {
            filters.endAt = `${this.addCalendarDays(endDate, 1)}T00:00:00`;
        }

        return filters;
    }

    private loadCompatibleServices(employeeId: string): void {
        if (this.activeServices.length === 0) {
            this.compatibleServices = [];
            this.isLoadingCompatibleServices = false;
            return;
        }

        this.isLoadingCompatibleServices = true;
        this.createErrorMessage = '';

        const employeeServices$ = this.activeServices.map(service =>
            this.http.get<EmployeesByServiceLookupResponse>(
                `/api/employees/by-service/${service.id}`
            )
        );

        forkJoin(employeeServices$).subscribe({
            next: responses => {
                if (this.createForm.controls.employeeId.value !== employeeId) {
                    return;
                }

                this.compatibleServices = this.activeServices.filter(
                    (_, index) => responses[index].employees.some(
                        employee => employee.id === employeeId
                    )
                );
                this.isLoadingCompatibleServices = false;
                this.cdr.markForCheck();
                if (this.createForm.controls.employeeId.value === employeeId) {
                    this.loadAvailableSlots();
                }
            },
            error: (error: unknown) => {
                if (this.createForm.controls.employeeId.value !== employeeId) {
                    return;
                }

                this.isLoadingCompatibleServices = false;
                this.createErrorMessage = this.getErrorMessage(
                    error,
                    'Impossible de charger les prestations proposées par cet employé.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    private loadAvailableSlots(): void {
        const { employeeId, serviceIds, date } = this.createForm.getRawValue();

        this.availableSlots = [];
        this.slotsErrorMessage = '';
        this.slotRequestKey = null;

        if (!employeeId || serviceIds.length === 0 || !date) {
            this.isLoadingSlots = false;
            return;
        }

        if (!this.salonSlug) {
            this.isLoadingSlots = false;
            this.slotsErrorMessage = 'Les informations du salon ne sont pas encore disponibles.';
            return;
        }

        let params = new HttpParams()
            .set('EmployeeId', employeeId)
            .set('Date', date);

        for (const serviceId of serviceIds) {
            params = params.append('ServiceIds', serviceId);
        }

        const requestKey = JSON.stringify({
            employeeId,
            serviceIds: [...serviceIds].sort(),
            date
        });
        this.slotRequestKey = requestKey;

        const headers = new HttpHeaders({
            'X-Salon-Slug': this.salonSlug
        });

        this.isLoadingSlots = true;
        this.http.get<AvailableAppointmentSlot[]>(
            '/api/public/appointments/available-slots',
            { params, headers }
        ).subscribe({
            next: slots => {
                if (this.slotRequestKey !== requestKey) {
                    return;
                }

                this.availableSlots = slots.filter(slot => slot.isAvailable);
                this.isLoadingSlots = false;
                this.cdr.markForCheck();
            },
            error: (error: unknown) => {
                if (this.slotRequestKey !== requestKey) {
                    return;
                }

                this.isLoadingSlots = false;
                this.slotsErrorMessage = this.getErrorMessage(
                    error,
                    'Impossible de charger les créneaux disponibles.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    private changeAppointmentStatus(
        appointment: AppointmentResponse,
        status: AppointmentStatus,
        cancellationReason?: string | null
    ): void {
        if (appointment.status !== AppointmentStatus.Confirmed || this.isUpdatingStatus) {
            return;
        }

        const request: ChangeAppointmentStatusRequest = {
            status,
            ...(status === AppointmentStatus.Cancelled
                ? { cancellationReason: cancellationReason ?? null }
                : {})
        };

        this.isUpdatingStatus = true;
        this.statusErrorMessage = '';
        this.cancellationErrorMessage = '';
        this.successMessage = '';

        this.appointmentService.changeStatus(appointment.id, request).subscribe({
            next: response => {
                const updatedAppointment: AppointmentResponse = {
                    ...appointment,
                    status: response.status,
                    cancellationReason: response.cancellationReason,
                    cancelledAt: response.cancelledAt
                };

                this.appointments = this.appointments.map(item =>
                    item.id === appointment.id ? updatedAppointment : item
                );

                if (this.selectedAppointment?.id === appointment.id) {
                    this.selectedAppointment = updatedAppointment;
                }

                this.isUpdatingStatus = false;
                this.isCancellationModalOpen = false;
                this.appointmentToCancel = null;
                this.successMessage = status === AppointmentStatus.Completed
                    ? 'Le rendez-vous a été marqué comme terminé.'
                    : status === AppointmentStatus.NoShow
                        ? 'Le rendez-vous a été marqué comme absent.'
                        : 'Le rendez-vous a été annulé.';

                this.loadAppointments();
                this.cdr.markForCheck();
            },
            error: (error: unknown) => {
                this.isUpdatingStatus = false;
                const message = this.getErrorMessage(
                    error,
                    'Impossible de modifier le statut du rendez-vous.'
                );

                if (status === AppointmentStatus.Cancelled) {
                    this.cancellationErrorMessage = message;
                } else {
                    this.statusErrorMessage = message;
                }

                this.cdr.markForCheck();
            }
        });
    }

    private getSalonCalendarDate(): string {
        const parts = new Intl.DateTimeFormat('en-US', {
            timeZone: 'Africa/Algiers',
            year: 'numeric',
            month: '2-digit',
            day: '2-digit'
        }).formatToParts(new Date());
        const year = parts.find(part => part.type === 'year')?.value ?? '';
        const month = parts.find(part => part.type === 'month')?.value ?? '';
        const day = parts.find(part => part.type === 'day')?.value ?? '';

        return `${year}-${month}-${day}`;
    }

    private getSalonCurrentDateTime(): string {
        const parts = new Intl.DateTimeFormat('en-US', {
            timeZone: 'Africa/Algiers',
            year: 'numeric',
            month: '2-digit',
            day: '2-digit',
            hour: '2-digit',
            minute: '2-digit',
            second: '2-digit',
            hourCycle: 'h23'
        }).formatToParts(new Date());
        const value = (type: string): string =>
            parts.find(part => part.type === type)?.value ?? '';

        return `${value('year')}-${value('month')}-${value('day')}T${value('hour')}:${value('minute')}:${value('second')}`;
    }

    private getAppointmentSalonDateTime(dateTime: string): string {
        if (!/(Z|[+-]\d{2}:\d{2})$/i.test(dateTime)) {
            return dateTime.slice(0, 19);
        }

        const parts = new Intl.DateTimeFormat('en-US', {
            timeZone: 'Africa/Algiers',
            year: 'numeric',
            month: '2-digit',
            day: '2-digit',
            hour: '2-digit',
            minute: '2-digit',
            second: '2-digit',
            hourCycle: 'h23'
        }).formatToParts(new Date(dateTime));
        const value = (type: string): string =>
            parts.find(part => part.type === type)?.value ?? '';

        return `${value('year')}-${value('month')}-${value('day')}T${value('hour')}:${value('minute')}:${value('second')}`;
    }

    private getEndOfCurrentWeek(date: string): string {
        const [year, month, day] = date.split('-').map(Number);
        const dateUtc = new Date(Date.UTC(year, month - 1, day));
        const daysUntilSunday = (7 - dateUtc.getUTCDay()) % 7;

        return this.addCalendarDays(date, daysUntilSunday);
    }

    private getStartOfCurrentWeek(date: string): string {
        const [year, month, day] = date.split('-').map(Number);
        const dateUtc = new Date(Date.UTC(year, month - 1, day));
        const daysSinceMonday = (dateUtc.getUTCDay() + 6) % 7;

        return this.addCalendarDays(date, -daysSinceMonday);
    }

    private addCalendarDays(date: string, days: number): string {
        const [year, month, day] = date.split('-').map(Number);
        const shifted = new Date(Date.UTC(year, month - 1, day + days));

        return [
            shifted.getUTCFullYear(),
            String(shifted.getUTCMonth() + 1).padStart(2, '0'),
            String(shifted.getUTCDate()).padStart(2, '0')
        ].join('-');
    }

    private asErrorBody(value: unknown): {
        message?: unknown;
        detail?: unknown;
        title?: unknown;
        errors?: Record<string, string[]>;
    } | null {
        if (typeof value !== 'object' || value === null) {
            return null;
        }

        return value as {
            message?: unknown;
            detail?: unknown;
            title?: unknown;
            errors?: Record<string, string[]>;
        };
    }
}