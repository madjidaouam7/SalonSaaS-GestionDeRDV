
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
import { map } from 'rxjs';

import { ServiceResponse } from '../../models/service.models';
import { ServiceService } from '../../services/service.service';

import { ServiceCategoryResponse } from '../../../service-categories/models/service-category.models';
import { ServiceCategoryService } from '../../../service-categories/services/service-category.service';

@Component({
    selector: 'app-services',
    standalone: true,
    imports: [CommonModule, ReactiveFormsModule],
    templateUrl: './services.component.html',
    styleUrl: './services.component.scss'
})
export class ServicesComponent implements OnInit {
    private readonly serviceService = inject(ServiceService);
    private readonly categoryService = inject(ServiceCategoryService);
    private readonly fb = inject(FormBuilder);
    private readonly cdr = inject(ChangeDetectorRef);

    services: ServiceResponse[] = [];
    categories: ServiceCategoryResponse[] = [];

    isLoading = true;
    isSaving = false;
    isDeleting = false;

    errorMessage = '';
    successMessage = '';
    modalError = '';

    isFormModalOpen = false;
    isDeleteModalOpen = false;
    isCategoryDropdownOpen = false;

    editingService: ServiceResponse | null = null;
    serviceToDelete: ServiceResponse | null = null;
    changingStatusId: string | null = null;

    readonly serviceForm = this.fb.nonNullable.group({
        serviceCategoryId: ['', Validators.required],
        name: ['', [Validators.required, Validators.maxLength(100)]],
        description: ['', Validators.maxLength(1000)],
        price: [0, [Validators.required, Validators.min(0)]],
        durationMinutes: [
            30,
            [
                Validators.required,
                Validators.min(1),
                Validators.pattern(/^\d+$/)
            ]
        ]
    });

    get activeServicesCount(): number {
        return this.services.filter(service => service.isActive).length;
    }

    get selectedCategoryName(): string {
        const selectedId = this.serviceForm.controls.serviceCategoryId.value;

        return this.categories.find(category => category.id === selectedId)?.name ?? '';
    }

    ngOnInit(): void {
        this.loadCategories();
        this.loadServices();
    }

    @HostListener('document:click')
    closeCategoryDropdownOnOutsideClick(): void {
        this.isCategoryDropdownOpen = false;
    }

    @HostListener('document:keydown.escape')
    closeCategoryDropdownOnEscape(): void {
        this.isCategoryDropdownOpen = false;
    }

    toggleCategoryDropdown(): void {
        if (this.isSaving) {
            return;
        }

        this.isCategoryDropdownOpen = !this.isCategoryDropdownOpen;
    }

    selectCategory(category: ServiceCategoryResponse): void {
        this.serviceForm.controls.serviceCategoryId.setValue(category.id);
        this.serviceForm.controls.serviceCategoryId.markAsTouched();
        this.isCategoryDropdownOpen = false;
    }

    loadCategories(): void {
        this.categoryService.getAll().subscribe({
            next: categories => {
                this.categories = [...categories].sort(
                    (a, b) => a.displayOrder - b.displayOrder
                );
                this.cdr.markForCheck();
            },
            error: (error: HttpErrorResponse) => {
                this.errorMessage = this.getErrorMessage(
                    error,
                    'Impossible de charger les catégories.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    loadServices(): void {
        this.isLoading = true;
        this.errorMessage = '';

        this.serviceService.getAll().subscribe({
            next: services => {
                this.services = [...services].sort((a, b) =>
                    a.name.localeCompare(b.name, 'fr')
                );
                this.isLoading = false;
                this.cdr.markForCheck();
            },
            error: (error: HttpErrorResponse) => {
                this.isLoading = false;
                this.errorMessage = this.getErrorMessage(
                    error,
                    'Impossible de charger les prestations.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    getCategoryName(categoryId: string): string {
        return this.categories.find(category => category.id === categoryId)?.name
            ?? 'Catégorie inconnue';
    }

    openCreateModal(): void {
        this.editingService = null;
        this.modalError = '';
        this.isCategoryDropdownOpen = false;

        this.serviceForm.reset({
            serviceCategoryId: '',
            name: '',
            description: '',
            price: 0,
            durationMinutes: 30
        });

        this.isFormModalOpen = true;
    }

    openEditModal(service: ServiceResponse): void {
        this.editingService = service;
        this.modalError = '';
        this.isCategoryDropdownOpen = false;

        this.serviceForm.reset({
            serviceCategoryId: service.serviceCategoryId,
            name: service.name,
            description: service.description ?? '',
            price: service.price,
            durationMinutes: service.durationMinutes
        });

        this.isFormModalOpen = true;
    }

    closeFormModal(): void {
        if (this.isSaving) {
            return;
        }

        this.isCategoryDropdownOpen = false;
        this.isFormModalOpen = false;
        this.editingService = null;
        this.modalError = '';
    }

    saveService(): void {
        this.serviceForm.markAllAsTouched();

        if (this.serviceForm.invalid || this.isSaving) {
            return;
        }

        const formValue = this.serviceForm.getRawValue();
        const name = formValue.name.trim();

        if (!name) {
            this.serviceForm.controls.name.setErrors({ required: true });
            return;
        }

        const request = {
            serviceCategoryId: formValue.serviceCategoryId,
            name,
            description: formValue.description.trim() || null,
            price: Number(formValue.price),
            durationMinutes: Number(formValue.durationMinutes)
        };

        this.isSaving = true;
        this.isCategoryDropdownOpen = false;
        this.modalError = '';
        this.successMessage = '';

        const request$ = this.editingService
            ? this.serviceService
                .update(this.editingService.id, request)
                .pipe(map(() => undefined))
            : this.serviceService
                .create(request)
                .pipe(map(() => undefined));

        request$.subscribe({
            next: () => {
                const wasEditing = this.editingService !== null;

                this.isSaving = false;
                this.isFormModalOpen = false;
                this.editingService = null;
                this.successMessage = wasEditing
                    ? 'Prestation modifiée avec succès.'
                    : 'Prestation créée avec succès.';

                this.loadServices();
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

    toggleStatus(service: ServiceResponse): void {
        if (this.changingStatusId) {
            return;
        }

        this.changingStatusId = service.id;
        this.errorMessage = '';
        this.successMessage = '';

        this.serviceService.changeStatus(service.id, !service.isActive).subscribe({
            next: () => {
                this.services = this.services.map(item =>
                    item.id === service.id
                        ? { ...item, isActive: !service.isActive }
                        : item
                );

                this.changingStatusId = null;
                this.successMessage = service.isActive
                    ? 'Prestation désactivée.'
                    : 'Prestation activée.';

                this.cdr.markForCheck();
            },
            error: (error: HttpErrorResponse) => {
                this.changingStatusId = null;
                this.errorMessage = this.getErrorMessage(
                    error,
                    'Impossible de modifier le statut de cette prestation.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    openDeleteModal(service: ServiceResponse): void {
        this.serviceToDelete = service;
        this.modalError = '';
        this.isDeleteModalOpen = true;
    }

    closeDeleteModal(): void {
        if (this.isDeleting) {
            return;
        }

        this.isDeleteModalOpen = false;
        this.serviceToDelete = null;
        this.modalError = '';
    }

    confirmDelete(): void {
        if (!this.serviceToDelete || this.isDeleting) {
            return;
        }

        const service = this.serviceToDelete;

        this.isDeleting = true;
        this.modalError = '';
        this.successMessage = '';

        this.serviceService.delete(service.id).subscribe({
            next: () => {
                this.isDeleting = false;
                this.isDeleteModalOpen = false;
                this.serviceToDelete = null;
                this.successMessage = 'Prestation supprimée avec succès.';

                this.loadServices();
                this.cdr.markForCheck();
            },
            error: (error: HttpErrorResponse) => {
                this.isDeleting = false;
                this.modalError = this.getErrorMessage(
                    error,
                    'Impossible de supprimer cette prestation.'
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
            return 'La prestation ou la catégorie demandée est introuvable.';
        }

        if (error.status === 409) {
            return 'Cette opération est en conflit avec les données existantes.';
        }

        return fallback;
    }
}
