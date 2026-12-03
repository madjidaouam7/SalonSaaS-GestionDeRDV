import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { finalize } from 'rxjs';

import { ServiceCategoryResponse } from '../../models/service-category.models';
import { ServiceCategoryService } from '../../services/service-category.service';
import { ServiceCategoryFormComponent } from '../service-category-form/service-category-form.component';

@Component({
  selector: 'app-service-categories',
  standalone: true,
  imports: [ServiceCategoryFormComponent],
  templateUrl: './service-categories.component.html',
  styleUrl: './service-categories.component.scss'
})
export class ServiceCategoriesComponent implements OnInit {
  private readonly service = inject(ServiceCategoryService);

  readonly categories = signal<ServiceCategoryResponse[]>([]);
  readonly isLoading = signal(true);
  readonly loadErrorMessage = signal('');
  readonly statusErrorMessage = signal('');
  readonly deleteErrorMessage = signal('');
  readonly successMessage = signal('');
  readonly statusUpdatingId = signal<string | null>(null);
  readonly isDeleting = signal(false);
  readonly isFormOpen = signal(false);
  readonly selectedCategory = signal<ServiceCategoryResponse | null>(null);
  readonly categoryToDelete = signal<ServiceCategoryResponse | null>(null);

  ngOnInit(): void {
    this.loadCategories();
  }

  loadCategories(): void {
    this.isLoading.set(true);
    this.loadErrorMessage.set('');

    this.service.getAll()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: categories => this.categories.set(categories),
        error: (error: unknown) => {
          this.loadErrorMessage.set(
            this.getHttpErrorMessage(
              error,
              'Impossible de charger les catégories de prestations.'
            )
          );
        }
      });
  }

  createCategory(): void {
    this.selectedCategory.set(null);
    this.isFormOpen.set(true);
  }

  editCategory(category: ServiceCategoryResponse): void {
    this.selectedCategory.set(category);
    this.isFormOpen.set(true);
  }

  closeForm(): void {
    this.isFormOpen.set(false);
    this.selectedCategory.set(null);
  }

  onCategorySaved(category: ServiceCategoryResponse): void {
    this.categories.update(categories => {
      const index = categories.findIndex(item => item.id === category.id);

      if (index < 0) {
        return [...categories, category];
      }

      return categories.map(item => item.id === category.id ? category : item);
    });
  }

  changeCategoryStatus(category: ServiceCategoryResponse): void {
    if (this.statusUpdatingId() !== null || this.isDeleting()) {
      return;
    }

    this.statusErrorMessage.set('');
    this.statusUpdatingId.set(category.id);
    this.service.changeStatus(category.id, { isActive: !category.isActive })
      .pipe(finalize(() => this.statusUpdatingId.set(null)))
      .subscribe({
        next: response => {
          this.categories.update(categories =>
            categories.map(item => item.id === response.id
              ? { ...item, ...response }
              : item)
          );
        },
        error: (error: unknown) => {
          this.statusErrorMessage.set(
            this.getHttpErrorMessage(
              error,
              'Impossible de modifier le statut de cette catégorie.'
            )
          );
        }
      });
  }

  requestDelete(category: ServiceCategoryResponse): void {
    if (this.isDeleting() || this.statusUpdatingId() !== null) {
      return;
    }

    this.deleteErrorMessage.set('');
    this.categoryToDelete.set(category);
  }

  cancelDelete(): void {
    if (this.isDeleting()) {
      return;
    }

    this.categoryToDelete.set(null);
    this.deleteErrorMessage.set('');
  }

  confirmDelete(): void {
    const category = this.categoryToDelete();

    if (!category || this.isDeleting()) {
      return;
    }

    this.deleteErrorMessage.set('');
    this.isDeleting.set(true);
    this.service.delete(category.id)
      .pipe(finalize(() => this.isDeleting.set(false)))
      .subscribe({
        next: () => {
          this.categories.update(categories =>
            categories.filter(item => item.id !== category.id)
          );
          this.categoryToDelete.set(null);
          this.successMessage.set(`La catégorie « ${category.name} » a été supprimée.`);
        },
        error: (error: unknown) => {
          this.deleteErrorMessage.set(
            this.getHttpErrorMessage(
              error,
              'Impossible de supprimer cette catégorie.'
            )
          );
        }
      });
  }

  clearSuccessMessage(): void {
    this.successMessage.set('');
  }

  private getHttpErrorMessage(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse && error.status === 0) {
      return 'Le serveur est injoignable. Vérifiez votre connexion et réessayez.';
    }

    return fallback;
  }
}
