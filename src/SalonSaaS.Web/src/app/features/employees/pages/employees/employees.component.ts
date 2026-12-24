
import {
    ChangeDetectorRef,
    Component,
    OnDestroy,
    OnInit,
    inject
} from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CommonModule } from '@angular/common';

import {
    EmployeeResponse,
    UpdateEmployeeRequest
} from '../../models/employee.models';
import { EmployeeService } from '../../services/employee.service';

@Component({
    selector: 'app-employees',
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule],
    templateUrl: './employees.component.html',
    styleUrl: './employees.component.scss'
})
export class EmployeesComponent implements OnInit, OnDestroy {
    private static readonly maximumPhotoSizeBytes = 5 * 1024 * 1024;
    readonly photoAccept = '.jpg,.jpeg,.png,.webp,image/jpeg,image/png,image/webp';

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
    selectedPhotoFile: File | null = null;
    selectedPhotoPreviewUrl: string | null = null;
    photoPreviewUnavailable = false;
    removePhotoRequested = false;
    photoError = '';

    readonly employeeForm = this.fb.nonNullable.group({
        firstName: ['', [Validators.required, Validators.maxLength(100)]],
        lastName: ['', Validators.maxLength(100)],
        phoneNumber: ['', Validators.maxLength(30)],
        email: ['', [Validators.email, Validators.maxLength(150)]],
        description: ['', Validators.maxLength(1000)]
    });

    get activeEmployeesCount(): number {
        return this.employees.filter(employee => employee.isActive).length;
    }

    ngOnInit(): void {
        this.loadEmployees();
    }

    ngOnDestroy(): void {
        this.releasePhotoPreviewUrl();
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
        this.resetPhotoDraft();

        this.employeeForm.reset({
            firstName: '',
            lastName: '',
            phoneNumber: '',
            email: '',
            description: ''
        });

        this.isFormModalOpen = true;
    }

    openEditModal(employee: EmployeeResponse): void {
        this.editingEmployee = employee;
        this.modalError = '';
        this.resetPhotoDraft();

        this.employeeForm.reset({
            firstName: employee.firstName,
            lastName: employee.lastName ?? '',
            phoneNumber: employee.phoneNumber ?? '',
            email: employee.email ?? '',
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
        this.resetPhotoDraft();
    }

    saveEmployee(): void {
        this.employeeForm.markAllAsTouched();

        if (this.employeeForm.invalid || this.isSaving || this.photoError) {
            return;
        }

        const formValue = this.employeeForm.getRawValue();
        const firstName = formValue.firstName.trim();

        if (!firstName) {
            this.employeeForm.controls.firstName.setErrors({ required: true });
            return;
        }

        const request: UpdateEmployeeRequest = {
            firstName,
            lastName: formValue.lastName.trim() || null,
            phoneNumber: formValue.phoneNumber.trim() || null,
            email: formValue.email.trim() || null,
            description: formValue.description.trim() || null
        };

        this.isSaving = true;
        this.modalError = '';
        this.successMessage = '';

        if (this.editingEmployee) {
            const employeeId = this.editingEmployee.id;

            this.employeeService.update(employeeId, request).subscribe({
                next: () => {
                    if (this.selectedPhotoFile) {
                        this.uploadEmployeePhoto(employeeId, this.selectedPhotoFile, true);
                    } else if (this.removePhotoRequested) {
                        this.deleteEmployeePhoto(employeeId);
                    } else {
                        this.completeFormSave('Employé modifié avec succès.');
                    }
                },
                error: (error: HttpErrorResponse) => {
                    this.isSaving = false;
                    this.modalError = this.getErrorMessage(
                        error,
                        'Une erreur est survenue lors de la modification de l’employé.'
                    );
                    this.cdr.markForCheck();
                }
            });

            return;
        }

        this.employeeService.create({ ...request, photoUrl: null }).subscribe({
            next: employee => {
                if (this.selectedPhotoFile) {
                    this.uploadEmployeePhoto(employee.id, this.selectedPhotoFile, false, employee);
                } else {
                    this.completeFormSave('Employé ajouté avec succès.');
                }
            },
            error: (error: HttpErrorResponse) => {
                this.isSaving = false;
                this.modalError = this.getErrorMessage(
                    error,
                    'Une erreur est survenue lors de la création de l’employé.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    get photoPreviewUrl(): string | null {
        if (this.photoPreviewUnavailable || this.removePhotoRequested) {
            return null;
        }

        return this.selectedPhotoPreviewUrl ?? this.editingEmployee?.photoUrl ?? null;
    }

    getDraftPhotoInitials(): string {
        if (this.editingEmployee) {
            return this.getInitials(this.editingEmployee) || '♙';
        }

        const firstName = this.employeeForm.controls.firstName.value.trim().charAt(0);
        const lastName = this.employeeForm.controls.lastName.value.trim().charAt(0);

        return `${firstName}${lastName}`.toUpperCase() || '♙';
    }

    openPhotoPicker(input: HTMLInputElement): void {
        if (this.isSaving) {
            return;
        }

        this.photoError = '';
        input.click();
    }

    onPhotoSelected(event: Event): void {
        const input = event.currentTarget as HTMLInputElement;
        const file = input.files?.[0] ?? null;
        input.value = '';

        if (!file) {
            return;
        }

        if (!/\.(jpe?g|png|webp)$/i.test(file.name)) {
            this.photoError = 'Choisissez une image au format JPG, JPEG, PNG ou WebP.';
            this.cdr.markForCheck();
            return;
        }

        if (file.size === 0 || file.size > EmployeesComponent.maximumPhotoSizeBytes) {
            this.photoError = file.size === 0
                ? 'Le fichier sélectionné est vide.'
                : 'La taille maximale d’une photo est de 5 Mio.';
            this.cdr.markForCheck();
            return;
        }

        this.clearSelectedPhoto();
        this.selectedPhotoFile = file;
        this.selectedPhotoPreviewUrl = URL.createObjectURL(file);
        this.removePhotoRequested = false;
        this.photoError = '';
        this.cdr.markForCheck();
    }

    cancelSelectedPhoto(): void {
        this.clearSelectedPhoto();
        this.removePhotoRequested = false;
        this.photoError = '';
    }

    requestPhotoRemoval(): void {
        this.clearSelectedPhoto();
        this.removePhotoRequested = true;
        this.photoError = '';
    }

    restoreExistingPhoto(): void {
        this.removePhotoRequested = false;
        this.photoPreviewUnavailable = false;
    }

    markPhotoPreviewUnavailable(): void {
        this.photoPreviewUnavailable = true;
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

    private uploadEmployeePhoto(
        employeeId: string,
        file: File,
        wasEditing: boolean,
        createdEmployee?: EmployeeResponse
    ): void {
        this.employeeService.uploadPhoto(employeeId, file).subscribe({
            next: () => {
                this.completeFormSave(
                    wasEditing
                        ? 'Employé modifié et photo enregistrée.'
                        : 'Employé ajouté et photo enregistrée.'
                );
            },
            error: (error: HttpErrorResponse) => {
                this.isSaving = false;

                if (wasEditing) {
                    this.modalError =
                        `Les informations de l’employé ont été enregistrées, mais la photo n’a pas pu être envoyée. ` +
                        `La photo actuelle est conservée. ${this.getErrorMessage(error, 'Vérifiez le fichier et réessayez.')}`;
                } else {
                    this.editingEmployee = createdEmployee ?? null;
                    this.modalError =
                        `Le profil a été créé, mais la photo n’a pas pu être envoyée. ` +
                        `Réessayez : le profil ne sera pas créé une seconde fois. ${this.getErrorMessage(error, 'Vérifiez le fichier et réessayez.')}`;
                }

                this.cdr.markForCheck();
            }
        });
    }

    private deleteEmployeePhoto(employeeId: string): void {
        this.employeeService.deletePhoto(employeeId).subscribe({
            next: () => this.completeFormSave('Employé modifié et photo supprimée.'),
            error: (error: HttpErrorResponse) => {
                this.isSaving = false;
                this.modalError =
                    `Les informations de l’employé ont été enregistrées, mais la photo n’a pas pu être supprimée. ` +
                    this.getErrorMessage(error, 'La photo actuelle est conservée. Réessayez.');
                this.cdr.markForCheck();
            }
        });
    }

    private completeFormSave(message: string): void {
        this.isSaving = false;
        this.isFormModalOpen = false;
        this.editingEmployee = null;
        this.modalError = '';
        this.successMessage = message;
        this.resetPhotoDraft();

        this.loadEmployees();
        this.cdr.markForCheck();
    }

    private resetPhotoDraft(): void {
        this.clearSelectedPhoto();
        this.removePhotoRequested = false;
        this.photoPreviewUnavailable = false;
        this.photoError = '';
    }

    private clearSelectedPhoto(): void {
        this.releasePhotoPreviewUrl();
        this.selectedPhotoFile = null;
        this.selectedPhotoPreviewUrl = null;
        this.photoPreviewUnavailable = false;
    }

    private releasePhotoPreviewUrl(): void {
        if (this.selectedPhotoPreviewUrl) {
            URL.revokeObjectURL(this.selectedPhotoPreviewUrl);
            this.selectedPhotoPreviewUrl = null;
        }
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
