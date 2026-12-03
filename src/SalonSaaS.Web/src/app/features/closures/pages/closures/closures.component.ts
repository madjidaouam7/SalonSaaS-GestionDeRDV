import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, HostListener, OnInit, inject } from '@angular/core';
import {
    AbstractControl,
    FormBuilder,
    ReactiveFormsModule,
    ValidationErrors,
    ValidatorFn,
    Validators
} from '@angular/forms';
import { forkJoin, map, of, switchMap } from 'rxjs';

import { EmployeeResponse } from '../../../employees/models/employee.models';
import { EmployeeService } from '../../../employees/services/employee.service';
import {
    EmployeeTimeOffRecord,
    EmployeeTimeOffView,
    SalonClosureRecord
} from '../../models/closure.models';
import { ClosureService } from '../../services/closure.service';

type ClosureScope = 'salon' | 'employee';
type PeriodSelection = 'single' | 'range';

type PendingDeletion =
    | { type: 'salon'; id: string }
    | { type: 'employee'; id: string; employeeId: string };

interface ClosureData {
    salonClosures: SalonClosureRecord[];
    employees: EmployeeResponse[];
    employeeTimeOffGroups: EmployeeTimeOffRecord[][];
}

@Component({
    selector: 'app-closures',
    standalone: true,
    imports: [ReactiveFormsModule],
    templateUrl: './closures.component.html',
    styleUrl: './closures.component.scss'
})
export class ClosuresComponent implements OnInit {
    private readonly formBuilder = inject(FormBuilder);
    private readonly closureService = inject(ClosureService);
    private readonly employeeService = inject(EmployeeService);
    private readonly cdr = inject(ChangeDetectorRef);

    readonly minDate = this.getTomorrowInSalonTimeZone();

    readonly form = this.formBuilder.nonNullable.group({
        scope: ['salon' as ClosureScope],
        employeeId: [''],
        periodSelection: ['single' as PeriodSelection],
        startDate: ['', [Validators.required, this.notBeforeMinDateValidator()]],
        endDate: [''],
        reason: ['', Validators.maxLength(300)]
    }, {
        validators: [this.dateRangeValidator()]
    });

    employees: EmployeeResponse[] = [];
    salonClosures: SalonClosureRecord[] = [];
    employeeTimeOffs: EmployeeTimeOffView[] = [];

    isLoading = true;
    isSubmitting = false;
    isDeleting = false;
    isEmployeeDropdownOpen = false;
    errorMessage = '';
    loadErrorMessage = '';
    successMessage = '';
    deleteErrorMessage = '';
    pendingDeletion: PendingDeletion | null = null;

    ngOnInit(): void {
        this.updateConditionalValidators();
        this.loadRecords();
    }

    get selectedEmployeeName(): string {
        const selectedId = this.form.controls.employeeId.value;
        const employee = this.employees.find(item => item.id === selectedId);

        return employee ? this.getEmployeeName(employee) : '';
    }

    get endDateMin(): string {
        return this.form.controls.startDate.value > this.minDate
            ? this.form.controls.startDate.value
            : this.minDate;
    }

    get pendingDeletionTitle(): string {
        return this.pendingDeletion?.type === 'salon'
            ? 'Supprimer la fermeture du salon ?'
            : 'Supprimer cette absence ?';
    }

    get pendingDeletionDescription(): string {
        const target = this.pendingDeletion;

        if (!target) {
            return '';
        }

        if (target.type === 'salon') {
            const closure = this.salonClosures.find(item => item.id === target.id);
            return closure
                ? this.formatDateRange(closure.startDateTime, closure.endDateTime)
                : '';
        }

        const timeOff = this.employeeTimeOffs.find(item => item.id === target.id);
        return timeOff
            ? `${timeOff.employeeName} · ${this.formatDateRange(timeOff.startDateTime, timeOff.endDateTime)}`
            : '';
    }

    selectScope(scope: ClosureScope): void {
        this.form.controls.scope.setValue(scope);
        this.form.controls.scope.markAsTouched();
        this.isEmployeeDropdownOpen = false;
        this.errorMessage = '';
        this.updateConditionalValidators();
    }

    selectPeriodSelection(selection: PeriodSelection): void {
        this.form.controls.periodSelection.setValue(selection);
        this.form.controls.periodSelection.markAsTouched();
        this.errorMessage = '';
        this.updateConditionalValidators();
    }

    toggleEmployeeDropdown(): void {
        if (this.isSubmitting || this.employees.length === 0) {
            return;
        }

        this.isEmployeeDropdownOpen = !this.isEmployeeDropdownOpen;
    }

    selectEmployee(employee: EmployeeResponse): void {
        this.form.controls.employeeId.setValue(employee.id);
        this.form.controls.employeeId.markAsTouched();
        this.isEmployeeDropdownOpen = false;
        this.errorMessage = '';
    }

    @HostListener('document:click', ['$event'])
    closeEmployeeDropdownOnOutsideClick(event: MouseEvent): void {
        const target = event.target as HTMLElement;

        if (!target.closest('.employee-select')) {
            this.isEmployeeDropdownOpen = false;
        }
    }

    @HostListener('document:keydown.escape')
    closeEmployeeDropdownOnEscape(): void {
        this.isEmployeeDropdownOpen = false;

        if (this.pendingDeletion && !this.isDeleting) {
            this.closeDeleteConfirmation();
        }
    }

    loadRecords(): void {
        this.isLoading = true;
        this.loadErrorMessage = '';

        forkJoin({
            closures: this.closureService.getSalonClosures(),
            employees: this.employeeService.getAll()
        }).pipe(
            switchMap(({ closures, employees }) => {
                if (employees.length === 0) {
                    return of({
                        salonClosures: closures.closures,
                        employees,
                        employeeTimeOffGroups: []
                    });
                }

                return forkJoin(
                    employees.map(employee =>
                        this.closureService.getEmployeeTimeOffs(employee.id)
                    )
                ).pipe(
                    map(employeeTimeOffGroups => ({
                        salonClosures: closures.closures,
                        employees,
                        employeeTimeOffGroups
                    }))
                );
            })
        ).subscribe({
            next: data => {
                this.setClosureData(data);
                this.isLoading = false;
                this.cdr.markForCheck();
            },
            error: (error: unknown) => {
                this.loadErrorMessage = this.getErrorMessage(
                    error,
                    'Impossible de charger les fermetures et les absences.'
                );
                this.isLoading = false;
                this.cdr.markForCheck();
            }
        });
    }

    submit(): void {
        if (this.isSubmitting) {
            return;
        }

        this.errorMessage = '';
        this.successMessage = '';
        this.updateConditionalValidators();

        if (this.form.invalid) {
            this.form.markAllAsTouched();
            return;
        }

        const values = this.form.getRawValue();
        const lastSelectedDate = values.periodSelection === 'single'
            ? values.startDate
            : values.endDate;
        const request = {
            startDateTime: `${values.startDate}T00:00:00`,
            endDateTime: `${this.addCalendarDays(lastSelectedDate, 1)}T00:00:00`,
            reason: values.reason.trim() || null
        };

        this.isSubmitting = true;
        const operation = values.scope === 'salon'
            ? this.closureService.createSalonClosure(request)
            : this.closureService.createEmployeeTimeOff(values.employeeId, request);

        operation.subscribe({
            next: () => {
                this.isSubmitting = false;
                this.successMessage = values.scope === 'salon'
                    ? 'La fermeture du salon a été enregistrée.'
                    : `L’absence de ${this.selectedEmployeeName} a été enregistrée.`;
                this.resetForm();
                this.cdr.markForCheck();
                this.loadRecords();
            },
            error: (error: unknown) => {
                this.isSubmitting = false;
                this.errorMessage = this.getErrorMessage(
                    error,
                    'Impossible d’enregistrer cette fermeture ou cette absence.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    requestDeleteSalonClosure(closure: SalonClosureRecord): void {
        this.pendingDeletion = { type: 'salon', id: closure.id };
        this.deleteErrorMessage = '';
    }

    requestDeleteEmployeeTimeOff(timeOff: EmployeeTimeOffView): void {
        this.pendingDeletion = {
            type: 'employee',
            id: timeOff.id,
            employeeId: timeOff.employeeId
        };
        this.deleteErrorMessage = '';
    }

    closeDeleteConfirmation(): void {
        if (this.isDeleting) {
            return;
        }

        this.pendingDeletion = null;
        this.deleteErrorMessage = '';
    }

    confirmDelete(): void {
        const target = this.pendingDeletion;

        if (!target || this.isDeleting) {
            return;
        }

        this.isDeleting = true;
        this.deleteErrorMessage = '';

        const operation = target.type === 'salon'
            ? this.closureService.deleteSalonClosure(target.id)
            : this.closureService.deleteEmployeeTimeOff(target.employeeId, target.id);

        operation.subscribe({
            next: () => {
                this.salonClosures = this.salonClosures.filter(
                    closure => closure.id !== target.id
                );
                this.employeeTimeOffs = this.employeeTimeOffs.filter(
                    timeOff => timeOff.id !== target.id
                );
                this.successMessage = target.type === 'salon'
                    ? 'La fermeture du salon a été supprimée.'
                    : 'L’absence de l’employé a été supprimée.';
                this.isDeleting = false;
                this.pendingDeletion = null;
                this.cdr.markForCheck();
            },
            error: (error: unknown) => {
                this.deleteErrorMessage = this.getErrorMessage(
                    error,
                    'Impossible de supprimer cet enregistrement.'
                );
                this.isDeleting = false;
                this.cdr.markForCheck();
            }
        });
    }

    dismissSuccessMessage(): void {
        this.successMessage = '';
    }

    getEmployeeName(employee: EmployeeResponse): string {
        return `${employee.firstName} ${employee.lastName ?? ''}`.trim();
    }

    formatDateTimeAsDate(dateTime: string): string {
        const [year, month, day] = dateTime.slice(0, 10).split('-').map(Number);
        const calendarDate = new Date(year, month - 1, day, 12);

        return new Intl.DateTimeFormat('fr-FR', {
            day: 'numeric',
            month: 'long',
            year: 'numeric'
        }).format(calendarDate);
    }

    formatDateRange(startDateTime: string, endDateTime: string): string {
        const startDate = startDateTime.slice(0, 10);
        const endDate = this.getInclusiveEndDate(endDateTime);

        if (startDate === endDate) {
            return this.formatDateTimeAsDate(startDateTime);
        }

        return `Du ${this.formatDateTimeAsDate(startDate)} au ${this.formatDateTimeAsDate(endDate)}`;
    }

    private setClosureData(data: ClosureData): void {
        this.employees = data.employees;
        this.salonClosures = [...data.salonClosures].sort(
            (a, b) => a.startDateTime.localeCompare(b.startDateTime)
        );
        this.employeeTimeOffs = data.employeeTimeOffGroups
            .flatMap((records, index) => records.map(record => ({
                ...record,
                employeeName: this.getEmployeeName(data.employees[index])
            })))
            .sort((a, b) => a.startDateTime.localeCompare(b.startDateTime));
    }

    private resetForm(): void {
        this.form.reset({
            scope: 'salon',
            employeeId: '',
            periodSelection: 'single',
            startDate: '',
            endDate: '',
            reason: ''
        });
        this.isEmployeeDropdownOpen = false;
        this.updateConditionalValidators();
    }

    private updateConditionalValidators(): void {
        const employeeId = this.form.controls.employeeId;
        const endDate = this.form.controls.endDate;

        employeeId.setValidators(
            this.form.controls.scope.value === 'employee'
                ? [Validators.required]
                : []
        );
        endDate.setValidators(
            this.form.controls.periodSelection.value === 'range'
                ? [Validators.required, this.notBeforeMinDateValidator()]
                : []
        );

        employeeId.updateValueAndValidity({ emitEvent: false });
        endDate.updateValueAndValidity({ emitEvent: false });
        this.form.updateValueAndValidity({ emitEvent: false });
    }

    private dateRangeValidator(): ValidatorFn {
        return (control: AbstractControl): ValidationErrors | null => {
            if (control.get('periodSelection')?.value !== 'range') {
                return null;
            }

            const startDate = control.get('startDate')?.value as string;
            const endDate = control.get('endDate')?.value as string;

            return startDate && endDate && endDate < startDate
                ? { invalidDateRange: true }
                : null;
        };
    }

    private notBeforeMinDateValidator(): ValidatorFn {
        return (control: AbstractControl): ValidationErrors | null => {
            const date = control.value as string;

            return date && date < this.minDate
                ? { dateInPast: true }
                : null;
        };
    }

    private getMinDate(): string {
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

    private getTomorrowInSalonTimeZone(): string {
        return this.addCalendarDays(this.getMinDate(), 1);
    }

    private addCalendarDays(date: string, amount: number): string {
        const [year, month, day] = date.split('-').map(Number);
        const nextDate = new Date(Date.UTC(year, month - 1, day + amount));

        return [
            nextDate.getUTCFullYear(),
            String(nextDate.getUTCMonth() + 1).padStart(2, '0'),
            String(nextDate.getUTCDate()).padStart(2, '0')
        ].join('-');
    }

    private getInclusiveEndDate(endDateTime: string): string {
        const endDate = endDateTime.slice(0, 10);
        const endTime = endDateTime.slice(11, 19);

        return endTime === '00:00:00'
            ? this.addCalendarDays(endDate, -1)
            : endDate;
    }

    private getErrorMessage(error: unknown, fallback: string): string {
        if (error instanceof HttpErrorResponse) {
            const body = error.error as {
                detail?: unknown;
                title?: unknown;
                message?: unknown;
                errors?: Record<string, string[]>;
            } | null;

            if (typeof body?.detail === 'string') {
                return body.detail;
            }

            if (typeof body?.message === 'string') {
                return body.message;
            }

            const validationError = body?.errors
                ? Object.values(body.errors).flat()[0]
                : undefined;

            if (validationError) {
                return validationError;
            }

            if (typeof body?.title === 'string') {
                return body.title;
            }
        }

        return fallback;
    }
}
