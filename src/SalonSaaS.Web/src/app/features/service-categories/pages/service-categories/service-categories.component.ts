
import { Component, OnInit, ChangeDetectorRef, inject } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';

import {
    ServiceCategoryResponse
} from '../../models/service-category.models';
import { ServiceCategoryService } from '../../services/service-category.service';

@Component({
    selector: 'app-service-categories',
    standalone: true,
    imports: [ReactiveFormsModule],
    templateUrl: './service-categories.component.html',
    styleUrl: './service-categories.component.scss'
})
export class ServiceCategoriesComponent implements OnInit {
    private readonly categoryService = inject(ServiceCategoryService);
    private readonly fb = inject(FormBuilder);
    private readonly cdr = inject(ChangeDetectorRef);

    categories: ServiceCategoryResponse[] = [];

    isLoading = true;
    isSaving = false;
    isDeleting = false;

    errorMessage = '';
    successMessage = '';

    modalError = '';
    isFormModalOpen = false;
    isDeleteModalOpen = false;

    editingCategory: ServiceCategoryResponse | null = null;
    categoryToDelete: ServiceCategoryResponse | null = null;
    changingStatusId: string | null = null;

    readonly categoryForm = this.fb.nonNullable.group({
        name: ['', [Validators.required, Validators.maxLength(100)]],
        displayOrder: [
            0,
            [
                Validators.required,
                Validators.min(0),
                Validators.pattern(/^\d+$/)
            ]
        ]
    });

    // Nombre de catégories actives
    get activeCategoriesCount(): number {
        return this.categories.filter(category => category.isActive).length;
    }

    ngOnInit(): void {
        this.loadCategories();
    }

    loadCategories(): void {
        this.isLoading = true;
        this.errorMessage = '';

        this.categoryService.getAll().subscribe({
            next: (categories) => {
                this.categories = [...categories].sort(
                    (a, b) => a.displayOrder - b.displayOrder
                );
                this.isLoading = false;
                this.cdr.markForCheck();
            },
            error: (error: HttpErrorResponse) => {
                this.isLoading = false;
                this.errorMessage = this.getErrorMessage(
                    error,
                    'Impossible de charger les catégories.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    openCreateModal(): void {
        this.editingCategory = null;
        this.modalError = '';
        this.categoryForm.reset({
            name: '',
            displayOrder: this.categories.length
        });
        this.isFormModalOpen = true;
    }

    openEditModal(category: ServiceCategoryResponse): void {
        this.editingCategory = category;
        this.modalError = '';

        this.categoryForm.reset({
            name: category.name,
            displayOrder: category.displayOrder
        });

        this.isFormModalOpen = true;
    }

    closeFormModal(): void {
        if (this.isSaving) {
            return;
        }

        this.isFormModalOpen = false;
        this.editingCategory = null;
        this.modalError = '';
        this.categoryForm.reset({
            name: '',
            displayOrder: 0
        });
    }

    saveCategory(): void {
        this.categoryForm.markAllAsTouched();

        if (this.categoryForm.invalid || this.isSaving) {
            return;
        }

        const formValue = this.categoryForm.getRawValue();

        const request = {
            name: formValue.name.trim(),
            displayOrder: Number(formValue.displayOrder)
        };

        if (!request.name) {
            this.categoryForm.controls.name.setErrors({ required: true });
            return;
        }

        this.isSaving = true;
        this.modalError = '';
        this.successMessage = '';

        const request$ = this.editingCategory
            ? this.categoryService.update(this.editingCategory.id, request)
            : this.categoryService.create(request);

        request$.subscribe({
            next: () => {
                this.isSaving = false;
                this.isFormModalOpen = false;
                this.successMessage = this.editingCategory
                    ? 'Catégorie modifiée avec succès.'
                    : 'Catégorie créée avec succès.';

                this.editingCategory = null;
                this.loadCategories();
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

    toggleStatus(category: ServiceCategoryResponse): void {
        if (this.changingStatusId) {
            return;
        }

        this.changingStatusId = category.id;
        this.errorMessage = '';
        this.successMessage = '';

        this.categoryService.changeStatus(category.id, {
            isActive: !category.isActive
        }).subscribe({
            next: (response) => {
                this.categories = this.categories.map((item) =>
                    item.id === category.id
                        ? { ...item, ...response }
                        : item
                );

                this.categories.sort(
                    (a, b) => a.displayOrder - b.displayOrder
                );

                this.changingStatusId = null;
                this.successMessage = response.isActive
                    ? 'Catégorie activée.'
                    : 'Catégorie désactivée.';

                this.cdr.markForCheck();
            },
            error: (error: HttpErrorResponse) => {
                this.changingStatusId = null;
                this.errorMessage = this.getErrorMessage(
                    error,
                    'Impossible de modifier le statut de cette catégorie.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    openDeleteModal(category: ServiceCategoryResponse): void {
        this.categoryToDelete = category;
        this.isDeleteModalOpen = true;
        this.modalError = '';
    }

    closeDeleteModal(): void {
        if (this.isDeleting) {
            return;
        }

        this.isDeleteModalOpen = false;
        this.categoryToDelete = null;
        this.modalError = '';
    }

    confirmDelete(): void {
        if (!this.categoryToDelete || this.isDeleting) {
            return;
        }

        const category = this.categoryToDelete;

        this.isDeleting = true;
        this.modalError = '';
        this.successMessage = '';

        this.categoryService.delete(category.id).subscribe({
            next: () => {
                this.isDeleting = false;
                this.isDeleteModalOpen = false;
                this.categoryToDelete = null;
                this.successMessage = 'Catégorie supprimée avec succès.';
                this.loadCategories();
                this.cdr.markForCheck();
            },
            error: (error: HttpErrorResponse) => {
                this.isDeleting = false;
                this.modalError = this.getErrorMessage(
                    error,
                    'Impossible de supprimer cette catégorie.'
                );
                this.cdr.markForCheck();
            }
        });
    }

    private getErrorMessage(
        error: HttpErrorResponse,
        fallback: string
    ): string {
        if (error.status === 0) {
            return 'Impossible de contacter le serveur. Vérifiez votre connexion.';
        }

        if (error.status === 409) {
            return 'Une catégorie portant ce nom existe déjà.';
        }

        if (error.status === 404) {
            return 'Cette catégorie est introuvable.';
        }

        if (error.status === 400) {
            return error.error?.message || 'Les données envoyées sont invalides.';
        }

        return fallback;
    }
}