
import {
    ChangeDetectorRef,
    Component,
    HostListener,
    OnInit,
    inject
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import {
    FormBuilder,
    ReactiveFormsModule,
    Validators
} from '@angular/forms';

import {
    EmployeeResponse,
    EmployeeWorkingScheduleMode,
    EmployeeDayOfWeek
} from '../../models/employee.models';

import {
    EmployeeWorkingPeriodResponse
} from '../../models/employee-working-period.models';

import { EmployeeService } from '../../services/employee.service';
import { EmployeeWorkingPeriodService } from '../../services/employee-working-period.service';

import { SalonWorkingPeriodResponse } from '../../../salon-working-hours/models/salon-working-period.models';
import { SalonWorkingPeriodService } from '../../../salon-working-hours/services/salon-working-period.service';

@Component({
    selector: 'app-employee-working-hours',
    standalone: true,
    imports: [
        CommonModule,
        ReactiveFormsModule
    ],
    templateUrl: './employee-working-hours.component.html',
    styleUrl: './employee-working-hours.component.scss'
})
export class EmployeeWorkingHoursComponent implements OnInit {
    private readonly fb = inject(FormBuilder);
    private readonly employeeService = inject(EmployeeService);
    private readonly employeeWorkingPeriodService = inject(EmployeeWorkingPeriodService);
    private readonly salonWorkingPeriodService = inject(SalonWorkingPeriodService);
    private readonly cdr = inject(ChangeDetectorRef);

    employees: EmployeeResponse[] = [];
    selectedEmployee: EmployeeResponse | null = null;

    employeeWorkingPeriods: EmployeeWorkingPeriodResponse[] = [];
    salonWorkingPeriods: SalonWorkingPeriodResponse[] = [];

    loading = false;
    saving = false;
    deleting = false;
    savingDayOff = false;

    errorMessage = '';
    successMessage = '';

    isModalOpen = false;
    isDeleteModalOpen = false;
    isEditMode = false;

    selectedPeriod: EmployeeWorkingPeriodResponse | null = null;
    periodToDelete: EmployeeWorkingPeriodResponse | null = null;

    isStartTimeDropdownOpen = false;
    isEndTimeDropdownOpen = false;
    isDayDropdownOpen = false;

    readonly scheduleModes = EmployeeWorkingScheduleMode;

    readonly days: { value: EmployeeDayOfWeek; label: string }[] = [
        { value: 1, label: 'Lundi' },
        { value: 2, label: 'Mardi' },
        { value: 3, label: 'Mercredi' },
        { value: 4, label: 'Jeudi' },
        { value: 5, label: 'Vendredi' },
        { value: 6, label: 'Samedi' },
        { value: 0, label: 'Dimanche' }
    ];

    readonly timeOptions: string[] = Array.from(
        { length: 48 },
        (_, index) => {
            const hours = Math.floor(index / 2);
            const minutes = index % 2 === 0 ? '00' : '30';

            return `${hours.toString().padStart(2, '0')}:${minutes}`;
        }
    );

    form = this.fb.group({
        dayOfWeek: [1 as EmployeeDayOfWeek, Validators.required],
        startTime: ['09:00', Validators.required],
        endTime: ['17:00', Validators.required]
    });

    ngOnInit(): void {
        this.loadEmployees();
        this.loadSalonWorkingPeriods();
    }

    get isCustomSchedule(): boolean {
        return this.selectedEmployee?.workingScheduleMode ===
            EmployeeWorkingScheduleMode.Custom;
    }

    get displayedWorkingPeriods(): SalonWorkingPeriodResponse[] |
        EmployeeWorkingPeriodResponse[] {
        return this.isCustomSchedule
            ? this.employeeWorkingPeriods
            : this.salonWorkingPeriods;
    }

    get availableDays(): { value: EmployeeDayOfWeek; label: string }[] {
        const existingDays = this.employeeWorkingPeriods.map(
            period => period.dayOfWeek
        );

        return this.days.filter(
            day => !existingDays.includes(day.value)
        );
    }

    isEmployeeDayOff(day: EmployeeDayOfWeek): boolean {
        return this.selectedEmployee?.daysOff.includes(day) ?? false;
    }

    setDayOff(day: EmployeeDayOfWeek, event: Event): void {
        const employee = this.selectedEmployee;

        if (!employee || this.savingDayOff) {
            return;
        }

        const isDayOff = (event.currentTarget as HTMLInputElement).checked;

        this.savingDayOff = true;
        this.errorMessage = '';
        this.employeeService.setDayOff(employee.id, {
            dayOfWeek: day,
            isDayOff
        }).subscribe({
            next: response => {
                this.savingDayOff = false;
                this.employees = this.employees.map(item =>
                    item.id === employee.id
                        ? { ...item, daysOff: response.daysOff }
                        : item
                );

                if (this.selectedEmployee?.id === employee.id) {
                    this.selectedEmployee = {
                        ...this.selectedEmployee,
                        daysOff: response.daysOff
                    };
                }

                this.successMessage = isDayOff
                    ? `${this.getDayLabel(day)} est défini comme jour de repos.`
                    : `${this.getDayLabel(day)} n'est plus un jour de repos.`;
                this.cdr.detectChanges();
            },
            error: error => {
                this.savingDayOff = false;
                this.errorMessage = this.getErrorMessage(
                    error,
                    'Impossible de modifier le jour de repos.'
                );
                this.cdr.detectChanges();
            }
        });
    }

    get selectedDayLabel(): string {
        const value = this.form.controls.dayOfWeek.value;

        return this.days.find(day => day.value === value)?.label ?? '';
    }

    toggleDayDropdown(): void {
        if (this.isEditMode) {
            return;
        }

        this.isDayDropdownOpen = !this.isDayDropdownOpen;
        this.isStartTimeDropdownOpen = false;
        this.isEndTimeDropdownOpen = false;
    }

    selectDay(day: EmployeeDayOfWeek): void {
        this.form.controls.dayOfWeek.setValue(day);
        this.form.controls.dayOfWeek.markAsTouched();
        this.isDayDropdownOpen = false;
    }

    loadEmployees(): void {
        this.loading = true;
        this.errorMessage = '';

        this.employeeService.getAll().subscribe({
            next: employees => {
                this.employees = employees.filter(employee => employee.isActive);

                if (this.selectedEmployee) {
                    const updatedEmployee = this.employees.find(
                        employee => employee.id === this.selectedEmployee?.id
                    );

                    if (updatedEmployee) {
                        this.selectedEmployee = updatedEmployee;
                        this.loadSelectedEmployeeSchedule();
                    } else {
                        this.selectedEmployee = null;
                        this.employeeWorkingPeriods = [];
                    }
                } else if (this.employees.length > 0) {
                    this.selectEmployee(this.employees[0]);
                }

                this.loading = false;
                this.cdr.detectChanges();
            },
            error: error => {
                this.loading = false;
                this.errorMessage = this.getErrorMessage(
                    error,
                    'Impossible de charger les employés.'
                );
                this.cdr.detectChanges();
            }
        });
    }

    loadSalonWorkingPeriods(): void {
        this.salonWorkingPeriodService.getAll().subscribe({
            next: response => {
                this.salonWorkingPeriods = [...response.workingPeriods].sort(
                    (a, b) => this.getDayOrder(a.dayOfWeek) -
                        this.getDayOrder(b.dayOfWeek)
                );

                this.cdr.detectChanges();
            },
            error: () => {
                this.errorMessage =
                    'Impossible de charger les horaires du salon.';
                this.cdr.detectChanges();
            }
        });
    }

    selectEmployee(employee: EmployeeResponse): void {
        this.selectedEmployee = employee;
        this.employeeWorkingPeriods = [];
        this.errorMessage = '';
        this.successMessage = '';

        this.loadSelectedEmployeeSchedule();
    }

    loadSelectedEmployeeSchedule(): void {
        if (!this.selectedEmployee) {
            return;
        }

        if (!this.isCustomSchedule) {
            this.employeeWorkingPeriods = [];
            this.cdr.detectChanges();
            return;
        }

        this.loading = true;

        this.employeeWorkingPeriodService
            .getAll(this.selectedEmployee.id)
            .subscribe({
                next: response => {
                    this.employeeWorkingPeriods = [
                        ...response.workingPeriods
                    ].sort(
                        (a, b) => this.getDayOrder(a.dayOfWeek) -
                            this.getDayOrder(b.dayOfWeek)
                    );

                    this.loading = false;
                    this.cdr.detectChanges();
                },
                error: error => {
                    this.loading = false;
                    this.errorMessage = this.getErrorMessage(
                        error,
                        'Impossible de charger les horaires de cet employé.'
                    );
                    this.cdr.detectChanges();
                }
            });
    }

    getDayOrder(day: number): number {
        return day === 0 ? 7 : day;
    }

    getDayLabel(day: number): string {
        return this.days.find(item => item.value === day)?.label ?? '';
    }

    formatTime(time: string): string {
        return time?.substring(0, 5) ?? '';
    }

    isDayClosed(day: number): boolean {
        const periods = this.displayedWorkingPeriods;

        return !periods.some(period => period.dayOfWeek === day);
    }

    getPeriodForDay(
        day: number
    ): SalonWorkingPeriodResponse | EmployeeWorkingPeriodResponse | undefined {
        return this.displayedWorkingPeriods.find(
            period => period.dayOfWeek === day
        );
    }

    openCreateModal(): void {
        if (!this.selectedEmployee) {
            return;
        }

        if (this.availableDays.length === 0) {
            this.errorMessage =
                'Tous les jours disposent déjà d’un horaire pour cet employé.';
            return;
        }

        this.isEditMode = false;
        this.selectedPeriod = null;
        this.isDayDropdownOpen = false;

        const firstAvailableDay = this.availableDays[0].value;

        this.form.reset({
            dayOfWeek: firstAvailableDay as EmployeeDayOfWeek,
            startTime: '09:00',
            endTime: '17:00'
        });

        this.errorMessage = '';
        this.successMessage = '';
        this.isModalOpen = true;
    }

    openEditModal(period: EmployeeWorkingPeriodResponse): void {
        this.isEditMode = true;
        this.selectedPeriod = period;
        this.isDayDropdownOpen = false;

        this.form.reset({
            dayOfWeek: period.dayOfWeek,
            startTime: this.formatTime(period.startTime),
            endTime: this.formatTime(period.endTime)
        });

        this.errorMessage = '';
        this.successMessage = '';
        this.isModalOpen = true;
    }

    closeModal(): void {
        if (this.saving) {
            return;
        }

        this.isModalOpen = false;
        this.isDayDropdownOpen = false;
        this.isStartTimeDropdownOpen = false;
        this.isEndTimeDropdownOpen = false;
        this.selectedPeriod = null;
    }

    saveWorkingPeriod(): void {
        if (!this.selectedEmployee || this.form.invalid) {
            this.form.markAllAsTouched();
            return;
        }

        const { dayOfWeek, startTime, endTime } = this.form.getRawValue();

        if (!dayOfWeek || !startTime || !endTime) {
            return;
        }

        if (startTime >= endTime) {
            this.errorMessage =
                'L’heure de fin doit être supérieure à l’heure de début.';
            return;
        }

        this.saving = true;
        this.errorMessage = '';

        const request = {
            dayOfWeek: dayOfWeek as EmployeeDayOfWeek,
            startTime,
            endTime
        };

        const operation = this.isEditMode && this.selectedPeriod
            ? this.employeeWorkingPeriodService.update(
                this.selectedPeriod.id,
                request
            )
            : this.employeeWorkingPeriodService.create(
                this.selectedEmployee.id,
                request
            );

        operation.subscribe({
            next: () => {
                this.saving = false;
                this.isModalOpen = false;
                this.isStartTimeDropdownOpen = false;
                this.isEndTimeDropdownOpen = false;
                this.isDayDropdownOpen = false;

                this.successMessage = this.isEditMode
                    ? 'Les horaires de l’employé ont été modifiés avec succès.'
                    : 'Les horaires de l’employé ont été ajoutés avec succès.';

                this.loadEmployees();
                this.loadSelectedEmployeeSchedule();
                this.cdr.detectChanges();
            },
            error: error => {
                this.saving = false;
                this.errorMessage = this.getErrorMessage(
                    error,
                    'Une erreur est survenue lors de l’enregistrement.'
                );
                this.cdr.detectChanges();
            }
        });
    }

    openDeleteModal(period: EmployeeWorkingPeriodResponse): void {
        this.periodToDelete = period;
        this.isDeleteModalOpen = true;
        this.errorMessage = '';
    }

    closeDeleteModal(): void {
        if (this.deleting) {
            return;
        }

        this.isDeleteModalOpen = false;
        this.periodToDelete = null;
    }

    confirmDelete(): void {
        if (!this.periodToDelete) {
            return;
        }

        this.deleting = true;
        this.errorMessage = '';

        this.employeeWorkingPeriodService
            .delete(this.periodToDelete.id)
            .subscribe({
                next: () => {
                    this.deleting = false;
                    this.isDeleteModalOpen = false;
                    this.periodToDelete = null;

                    this.successMessage =
                        'Les horaires ont été supprimés avec succès.';

                    this.loadSelectedEmployeeSchedule();
                    this.cdr.detectChanges();
                },
                error: error => {
                    this.deleting = false;
                    this.errorMessage = this.getErrorMessage(
                        error,
                        'Impossible de supprimer ces horaires.'
                    );
                    this.cdr.detectChanges();
                }
            });
    }

    resetWorkingSchedule(): void {
        if (!this.selectedEmployee || !this.isCustomSchedule) {
            return;
        }

        const confirmed = window.confirm(
            'Voulez-vous vraiment rétablir les horaires du salon pour cet employé ?'
        );

        if (!confirmed) {
            return;
        }

        this.saving = true;
        this.errorMessage = '';

        this.employeeService
            .resetWorkingSchedule(this.selectedEmployee.id)
            .subscribe({
                next: () => {
                    this.saving = false;
                    this.successMessage =
                        'Les horaires du salon ont été rétablis pour cet employé.';

                    this.loadEmployees();
                    this.cdr.detectChanges();
                },
                error: error => {
                    this.saving = false;
                    this.errorMessage = this.getErrorMessage(
                        error,
                        'Impossible de rétablir les horaires du salon.'
                    );
                    this.cdr.detectChanges();
                }
            });
    }

    selectStartTime(time: string): void {
        this.form.controls.startTime.setValue(time);
        this.isStartTimeDropdownOpen = false;
    }

    selectEndTime(time: string): void {
        this.form.controls.endTime.setValue(time);
        this.isEndTimeDropdownOpen = false;
    }

    toggleStartTimeDropdown(): void {
        this.isStartTimeDropdownOpen = !this.isStartTimeDropdownOpen;
        this.isEndTimeDropdownOpen = false;
        this.isDayDropdownOpen = false;
    }

    toggleEndTimeDropdown(): void {
        this.isEndTimeDropdownOpen = !this.isEndTimeDropdownOpen;
        this.isStartTimeDropdownOpen = false;
        this.isDayDropdownOpen = false;
    }

    dismissSuccessMessage(): void {
        this.successMessage = '';
    }

    @HostListener('document:click', ['$event'])
    onDocumentClick(event: MouseEvent): void {
        const target = event.target as HTMLElement;

        if (!target.closest('.time-select-container, .day-select-container')) {
            this.isDayDropdownOpen = false;
            this.isStartTimeDropdownOpen = false;
            this.isEndTimeDropdownOpen = false;
        }
    }

    @HostListener('document:keydown.escape')
    onEscape(): void {
        this.isStartTimeDropdownOpen = false;
        this.isEndTimeDropdownOpen = false;

        if (this.isModalOpen && !this.saving) {
            this.closeModal();
        }

        if (this.isDeleteModalOpen && !this.deleting) {
            this.closeDeleteModal();
        }
    }

    private getErrorMessage(
        error: unknown,
        fallback: string
    ): string {
        if (error instanceof HttpErrorResponse) {
            if (typeof error.error === 'string' && error.error.trim()) {
                return error.error;
            }

            if (error.error?.message) {
                return error.error.message;
            }

            if (error.error?.title) {
                return error.error.title;
            }
        }

        return fallback;
    }
}
