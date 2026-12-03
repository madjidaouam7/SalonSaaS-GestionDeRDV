
import {
    ChangeDetectorRef,
    Component,
    HostListener,
    OnInit,
    inject
} from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';

import {
    SalonWorkingPeriodResponse
} from '../../models/salon-working-period.models';

import {
    SalonWorkingPeriodService
} from '../../services/salon-working-period.service';

interface WeekDay {
    value: number;
    label: string;
}

@Component({
    selector: 'app-salon-working-hours',
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule],
    templateUrl: './salon-working-hours.component.html',
    styleUrl: './salon-working-hours.component.scss'
})
export class SalonWorkingHoursComponent implements OnInit {
    private readonly workingPeriodService = inject(SalonWorkingPeriodService);
    private readonly fb = inject(FormBuilder);
    private readonly cdr = inject(ChangeDetectorRef);

    readonly weekDays: WeekDay[] = [
        { value: 1, label: 'Lundi' },
        { value: 2, label: 'Mardi' },
        { value: 3, label: 'Mercredi' },
        { value: 4, label: 'Jeudi' },
        { value: 5, label: 'Vendredi' },
        { value: 6, label: 'Samedi' },
        { value: 0, label: 'Dimanche' }
    ];

    workingPeriods: SalonWorkingPeriodResponse[] = [];

    isLoading = true;
    isSaving = false;
    isDeleting = false;

    errorMessage = '';
    successMessage = '';
    modalError = '';

    isFormModalOpen = false;
    isDeleteModalOpen = false;

    editingPeriod: SalonWorkingPeriodResponse | null = null;
    periodToDelete: SalonWorkingPeriodResponse | null = null;

    selectedDays: number[] = [];

    isStartTimeDropdownOpen = false;
    isEndTimeDropdownOpen = false;

    readonly timeOptions: string[] = Array.from(
        { length: 24 * 2 },
        (_, index) => {
            const hours = Math.floor(index / 2);
            const minutes = (index % 2) * 30;

            return `${String(hours).padStart(2, '0')}:${String(minutes).padStart(2, '0')}`;
        }
    );

    readonly workingHoursForm = this.fb.nonNullable.group({
        dayOfWeek: [1, Validators.required],
        startTime: ['09:00', Validators.required],
        endTime: ['18:00', Validators.required]
    });

    get openDaysCount(): number {
        return this.workingPeriods.length;
    }

    get closedDaysCount(): number {
        return 7 - this.openDaysCount;
    }

    ngOnInit(): void {
        this.loadWorkingPeriods();
    }

    loadWorkingPeriods(): void {
        this.isLoading = true;
        this.errorMessage = '';

        this.workingPeriodService.getAll().subscribe({
            next: response => {
                this.workingPeriods = [...response.workingPeriods].sort(
                    (a, b) =>
                        this.getDayIndex(a.dayOfWeek) -
                        this.getDayIndex(b.dayOfWeek)
                );

                this.isLoading = false;
                this.cdr.markForCheck();
            },
            error: (error: HttpErrorResponse) => {
                this.isLoading = false;
                this.errorMessage = this.getErrorMessage(
                    error,
                    'Impossible de charger les horaires du salon.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    getDayIndex(dayOfWeek: number): number {
        return this.weekDays.findIndex(day => day.value === dayOfWeek);
    }

    getDayName(dayOfWeek: number): string {
        return this.weekDays.find(day => day.value === dayOfWeek)?.label
            ?? 'Jour inconnu';
    }

    getWorkingPeriod(dayOfWeek: number): SalonWorkingPeriodResponse | undefined {
        return this.workingPeriods.find(
            period => period.dayOfWeek === dayOfWeek
        );
    }

    formatTime(time: string): string {
        return time?.substring(0, 5) ?? '';
    }

    isDayOpen(dayOfWeek: number): boolean {
        return !!this.getWorkingPeriod(dayOfWeek);
    }

    toggleTimeDropdown(type: 'start' | 'end'): void {
        if (this.isSaving) {
            return;
        }

        if (type === 'start') {
            this.isStartTimeDropdownOpen = !this.isStartTimeDropdownOpen;
            this.isEndTimeDropdownOpen = false;
        } else {
            this.isEndTimeDropdownOpen = !this.isEndTimeDropdownOpen;
            this.isStartTimeDropdownOpen = false;
        }
    }

    selectTime(type: 'startTime' | 'endTime', time: string): void {
        this.workingHoursForm.controls[type].setValue(time);
        this.workingHoursForm.controls[type].markAsTouched();

        this.closeTimeDropdowns();
    }

    closeTimeDropdowns(): void {
        this.isStartTimeDropdownOpen = false;
        this.isEndTimeDropdownOpen = false;
    }

    @HostListener('document:click', ['$event'])
    onDocumentClick(event: MouseEvent): void {
        const target = event.target;

        if (
            target instanceof Element &&
            !target.closest('.time-select')
        ) {
            this.closeTimeDropdowns();
        }
    }

    @HostListener('document:keydown.escape')
    onEscapeKey(): void {
        this.closeTimeDropdowns();
    }

    openCreateModal(dayOfWeek?: number): void {
        this.closeTimeDropdowns();

        this.editingPeriod = null;
        this.modalError = '';
        this.selectedDays = dayOfWeek !== undefined ? [dayOfWeek] : [];

        this.workingHoursForm.reset({
            dayOfWeek: dayOfWeek ?? 1,
            startTime: '09:00',
            endTime: '18:00'
        });

        this.isFormModalOpen = true;
    }

    openEditModal(period: SalonWorkingPeriodResponse): void {
        this.closeTimeDropdowns();

        this.editingPeriod = period;
        this.selectedDays = [];
        this.modalError = '';

        this.workingHoursForm.reset({
            dayOfWeek: period.dayOfWeek,
            startTime: this.formatTime(period.startTime),
            endTime: this.formatTime(period.endTime)
        });

        this.isFormModalOpen = true;
    }

    closeFormModal(): void {
        if (this.isSaving) {
            return;
        }

        this.closeTimeDropdowns();

        this.isFormModalOpen = false;
        this.editingPeriod = null;
        this.selectedDays = [];
        this.modalError = '';
    }

    toggleDaySelection(dayOfWeek: number): void {
        if (this.isDayOpen(dayOfWeek)) {
            return;
        }

        if (this.selectedDays.includes(dayOfWeek)) {
            this.selectedDays = this.selectedDays.filter(
                day => day !== dayOfWeek
            );
        } else {
            this.selectedDays = [...this.selectedDays, dayOfWeek];
        }
    }

    isDaySelected(dayOfWeek: number): boolean {
        return this.selectedDays.includes(dayOfWeek);
    }

    saveWorkingHours(): void {
        this.closeTimeDropdowns();
        this.workingHoursForm.markAllAsTouched();

        if (this.workingHoursForm.invalid || this.isSaving) {
            return;
        }

        const formValue = this.workingHoursForm.getRawValue();

        if (formValue.startTime >= formValue.endTime) {
            this.modalError =
                'L’heure de fermeture doit être postérieure à l’heure d’ouverture.';
            return;
        }

        if (!this.editingPeriod && this.selectedDays.length === 0) {
            this.modalError = 'Veuillez sélectionner au moins un jour.';
            return;
        }

        const startTime = `${formValue.startTime}:00`;
        const endTime = `${formValue.endTime}:00`;

        this.isSaving = true;
        this.modalError = '';
        this.successMessage = '';

        const wasEditing = this.editingPeriod !== null;

        const handleSuccess = (): void => {
            this.isSaving = false;
            this.isFormModalOpen = false;
            this.editingPeriod = null;
            this.selectedDays = [];

            this.successMessage = wasEditing
                ? 'Horaires modifiés avec succès.'
                : 'Horaires ajoutés avec succès.';

            this.loadWorkingPeriods();
            this.cdr.markForCheck();
        };

        const handleError = (error: HttpErrorResponse): void => {
            this.isSaving = false;
            this.modalError = this.getErrorMessage(
                error,
                'Une erreur est survenue lors de l’enregistrement des horaires.'
            );
            this.cdr.markForCheck();
        };

        if (this.editingPeriod) {
            this.workingPeriodService.update(this.editingPeriod.id, {
                dayOfWeek: formValue.dayOfWeek,
                startTime,
                endTime
            }).subscribe({
                next: handleSuccess,
                error: handleError
            });
        } else {
            this.workingPeriodService.create({
                daysOfWeek: [...this.selectedDays],
                startTime,
                endTime
            }).subscribe({
                next: handleSuccess,
                error: handleError
            });
        }
    }

    openDeleteModal(period: SalonWorkingPeriodResponse): void {
        this.periodToDelete = period;
        this.modalError = '';
        this.isDeleteModalOpen = true;
    }

    closeDeleteModal(): void {
        if (this.isDeleting) {
            return;
        }

        this.isDeleteModalOpen = false;
        this.periodToDelete = null;
        this.modalError = '';
    }

    confirmDelete(): void {
        if (!this.periodToDelete || this.isDeleting) {
            return;
        }

        const period = this.periodToDelete;

        this.isDeleting = true;
        this.modalError = '';
        this.successMessage = '';

        this.workingPeriodService.delete(period.id).subscribe({
            next: () => {
                this.isDeleting = false;
                this.isDeleteModalOpen = false;
                this.periodToDelete = null;

                this.successMessage =
                    `${this.getDayName(period.dayOfWeek)} est maintenant fermé.`;

                this.loadWorkingPeriods();
                this.cdr.markForCheck();
            },
            error: (error: HttpErrorResponse) => {
                this.isDeleting = false;
                this.modalError = this.getErrorMessage(
                    error,
                    'Impossible de supprimer cet horaire.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    dismissSuccessMessage(): void {
        this.successMessage = '';
    }

    private getErrorMessage(
        error: HttpErrorResponse,
        fallback: string
    ): string {
        if (error.status === 0) {
            return 'Impossible de contacter le serveur. Vérifiez votre connexion.';
        }

        const apiMessage =
            error.error?.message ||
            error.error?.detail ||
            error.error?.title;

        if (apiMessage) {
            return apiMessage;
        }

        if (error.status === 400) {
            return 'Les données envoyées sont invalides.';
        }

        if (error.status === 404) {
            return 'L’horaire demandé est introuvable.';
        }

        if (error.status === 409) {
            return 'Un horaire existe déjà pour l’un des jours sélectionnés ou cette opération est incompatible avec les données existantes.';
        }

        return fallback;
    }
}
