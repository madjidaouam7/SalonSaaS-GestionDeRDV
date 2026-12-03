
import {
    ChangeDetectorRef,
    Component,
    OnInit,
    inject
} from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';

import { EmployeeResponse } from '../../models/employee.models';
import { EmployeeService } from '../../services/employee.service';

@Component({
    selector: 'app-employees',
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule],
    templateUrl: './employees.component.html',
    styleUrl: './employees.component.scss'
})
export class EmployeesComponent implements OnInit {
    private readonly employeeService = inject(EmployeeService);
    private readonly fb = inject(FormBuilder);
    private readonly cdr = inject(ChangeDetectorRef);

    employees: EmployeeResponse[] = [];

    isLoading = true;
    isSaving = false;
    isDeleting = false;

    errorMessage = '';
    successMessage = '';
    modalError = '';

    isFormModalOpen = false;
    isDeleteModalOpen = false;

    editingEmployee: EmployeeResponse | null = null;
    employeeToDelete: EmployeeResponse | null = null;
    changingStatusId: string | null = null;

    readonly employeeForm = this.fb.nonNullable.group({
        firstName: ['', [Validators.required, Validators.maxLength(100)]],
        lastName: ['', Validators.maxLength(100)],
        phoneNumber: ['', Validators.maxLength(30)],
        email: ['', [Validators.email, Validators.maxLength(150)]],
        photoUrl: ['', Validators.maxLength(500)],
        description: ['', Validators.maxLength(1000)]
    });

    get activeEmployeesCount(): number {
        return this.employees.filter(employee => employee.isActive).length;
    }

    ngOnInit(): void {
        this.loadEmployees();
    }

    loadEmployees(): void {
        this.isLoading = true;
        this.errorMessage = '';

        this.employeeService.getAll().subscribe({
            next: employees => {
                this.employees = [...employees].sort((a, b) =>
                    a.firstName.localeCompare(b.firstName, 'fr')
                );

                this.isLoading = false;
                this.cdr.markForCheck();
            },
            error: (error: HttpErrorResponse) => {
                this.isLoading = false;
                this.errorMessage = this.getErrorMessage(
                    error,
                    'Impossible de charger les employés.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    getFullName(employee: EmployeeResponse): string {
        return `${employee.firstName} ${employee.lastName ?? ''}`.trim();
    }

    getInitials(employee: EmployeeResponse): string {
        const firstName = employee.firstName?.trim().charAt(0) ?? '';
        const lastName = employee.lastName?.trim().charAt(0) ?? '';

        return `${firstName}${lastName}`.toUpperCase();
    }

    openCreateModal(): void {
        this.editingEmployee = null;
        this.modalError = '';

        this.employeeForm.reset({
            firstName: '',
            lastName: '',
            phoneNumber: '',
            email: '',
            photoUrl: '',
            description: ''
        });

        this.isFormModalOpen = true;
    }

    openEditModal(employee: EmployeeResponse): void {
        this.editingEmployee = employee;
        this.modalError = '';

        this.employeeForm.reset({
            firstName: employee.firstName,
            lastName: employee.lastName ?? '',
            phoneNumber: employee.phoneNumber ?? '',
            email: employee.email ?? '',
            photoUrl: employee.photoUrl ?? '',
            description: employee.description ?? ''
        });

        this.isFormModalOpen = true;
    }

    closeFormModal(): void {
        if (this.isSaving) {
            return;
        }

        this.isFormModalOpen = false;
        this.editingEmployee = null;
        this.modalError = '';
    }

    saveEmployee(): void {
        this.employeeForm.markAllAsTouched();

        if (this.employeeForm.invalid || this.isSaving) {
            return;
        }

        const formValue = this.employeeForm.getRawValue();
        const firstName = formValue.firstName.trim();

        if (!firstName) {
            this.employeeForm.controls.firstName.setErrors({ required: true });
            return;
        }

        const request = {
            firstName,
            lastName: formValue.lastName.trim() || null,
            phoneNumber: formValue.phoneNumber.trim() || null,
            email: formValue.email.trim() || null,
            photoUrl: formValue.photoUrl.trim() || null,
            description: formValue.description.trim() || null
        };

        this.isSaving = true;
        this.modalError = '';
        this.successMessage = '';

        const wasEditing = this.editingEmployee !== null;

        const request$ = wasEditing
            ? this.employeeService.update(this.editingEmployee!.id, request)
            : this.employeeService.create(request);

        request$.subscribe({
            next: () => {
                this.isSaving = false;
                this.isFormModalOpen = false;
                this.editingEmployee = null;

                this.successMessage = wasEditing
                    ? 'Employé modifié avec succès.'
                    : 'Employé ajouté avec succès.';

                this.loadEmployees();
                this.cdr.markForCheck();
            },
            error: (error: HttpErrorResponse) => {
                this.isSaving = false;
                this.modalError = this.getErrorMessage(
                    error,
                    'Une erreur est survenue lors de l’enregistrement.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    toggleStatus(employee: EmployeeResponse): void {
        if (this.changingStatusId) {
            return;
        }

        this.changingStatusId = employee.id;
        this.errorMessage = '';
        this.successMessage = '';

        this.employeeService
            .changeStatus(employee.id, !employee.isActive)
            .subscribe({
                next: () => {
                    this.employees = this.employees.map(item =>
                        item.id === employee.id
                            ? { ...item, isActive: !employee.isActive }
                            : item
                    );

                    this.changingStatusId = null;
                    this.successMessage = employee.isActive
                        ? 'Employé désactivé.'
                        : 'Employé activé.';

                    this.cdr.markForCheck();
                },
                error: (error: HttpErrorResponse) => {
                    this.changingStatusId = null;
                    this.errorMessage = this.getErrorMessage(
                        error,
                        'Impossible de modifier le statut de cet employé.'
                    );
                    this.cdr.markForCheck();
                }
            });
    }

    openDeleteModal(employee: EmployeeResponse): void {
        this.employeeToDelete = employee;
        this.modalError = '';
        this.isDeleteModalOpen = true;
    }

    closeDeleteModal(): void {
        if (this.isDeleting) {
            return;
        }

        this.isDeleteModalOpen = false;
        this.employeeToDelete = null;
        this.modalError = '';
    }

    confirmDelete(): void {
        if (!this.employeeToDelete || this.isDeleting) {
            return;
        }

        const employee = this.employeeToDelete;

        this.isDeleting = true;
        this.modalError = '';
        this.successMessage = '';

        this.employeeService.delete(employee.id).subscribe({
            next: () => {
                this.isDeleting = false;
                this.isDeleteModalOpen = false;
                this.employeeToDelete = null;
                this.successMessage = 'Employé supprimé avec succès.';

                this.loadEmployees();
                this.cdr.markForCheck();
            },
            error: (error: HttpErrorResponse) => {
                this.isDeleting = false;
                this.modalError = this.getErrorMessage(
                    error,
                    'Impossible de supprimer cet employé.'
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
            return 'L’employé demandé est introuvable.';
        }

        if (error.status === 409) {
            return 'Cette opération est impossible car cet employé est lié à des données existantes.';
        }

        return fallback;
    }
}
