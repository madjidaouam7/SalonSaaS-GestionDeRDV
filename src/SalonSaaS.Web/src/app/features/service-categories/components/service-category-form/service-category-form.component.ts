import { HttpErrorResponse } from '@angular/common/http';
import { Component, effect, inject, input, output, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';

import {
  CreateServiceCategoryRequest,
  ServiceCategoryResponse,
  UpdateServiceCategoryRequest
} from '../../models/service-category.models';
import { ServiceCategoryService } from '../../services/service-category.service';

@Component({
  selector: 'app-service-category-form',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './service-category-form.component.html',
  styleUrl: './service-category-form.component.scss'
})
export class ServiceCategoryFormComponent {
  private readonly formBuilder = inject(FormBuilder);
  private readonly service = inject(ServiceCategoryService);

  readonly category = input<ServiceCategoryResponse | null>(null);
  readonly saved = output<ServiceCategoryResponse>();
  readonly cancelled = output<void>();

  readonly isSaving = signal(false);
  readonly errorMessage = signal('');
  readonly successMessage = signal('');

  readonly categoryForm = this.formBuilder.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(100)]],
    displayOrder: [
      0,
      [Validators.required, Validators.min(0), Validators.pattern(/^\d+$/)]
    ]
  });

  constructor() {
    effect(() => {
      const category = this.category();

      this.categoryForm.reset({
        name: category?.name ?? '',
        displayOrder: category?.displayOrder ?? 0
      });
      this.categoryForm.markAsPristine();
      this.errorMessage.set('');
      this.successMessage.set('');
    });
  }

  save(): void {
    this.errorMessage.set('');
    this.successMessage.set('');

    if (this.categoryForm.invalid) {
      this.categoryForm.markAllAsTouched();
      return;
    }

    const values = this.categoryForm.getRawValue();
    const request: CreateServiceCategoryRequest & UpdateServiceCategoryRequest = {
      name: values.name.trim(),
      displayOrder: values.displayOrder
    };
    const category = this.category();

    this.isSaving.set(true);
    const operation = category
      ? this.service.update(category.id, request)
      : this.service.create(request);

    operation
      .pipe(finalize(() => this.isSaving.set(false)))
      .subscribe({
        next: savedCategory => {
          this.categoryForm.markAsPristine();
          this.successMessage.set(
            category
              ? 'La catégorie a été modifiée.'
              : 'La catégorie a été créée.'
          );
          this.saved.emit(savedCategory);
        },
        error: (error: unknown) => {
          this.errorMessage.set(this.getErrorMessage(error));
        }
      });
  }

  clearMessages(): void {
    this.errorMessage.set('');
    this.successMessage.set('');
  }

  private getErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 0) {
        return 'Le serveur est injoignable. Vérifiez votre connexion et réessayez.';
      }

      if (error.status === 409) {
        return 'Une catégorie portant ce nom existe déjà dans votre salon.';
      }
    }

    return 'Impossible d’enregistrer la catégorie. Vérifiez les champs et réessayez.';
  }
}
