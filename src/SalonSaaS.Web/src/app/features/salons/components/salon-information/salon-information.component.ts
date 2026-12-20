import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';

import {
  ChangeSalonSlugRequest,
  UpdateSalonRequest
} from '../../models/salon.models';
import { SalonService } from '../../services/salon.service';

@Component({
  selector: 'app-salon-information',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './salon-information.component.html',
  styleUrl: './salon-information.component.scss'
})
export class SalonInformationComponent implements OnInit {
  private readonly formBuilder = inject(FormBuilder);
  private readonly salonService = inject(SalonService);

  readonly isLoading = signal(true);
  readonly loadErrorMessage = signal('');
  readonly currentSlug = signal('');
  readonly isPublished = signal(false);
  readonly publicLinkSuccessMessage = signal('');
  readonly publicLinkErrorMessage = signal('');
  readonly isChangingPublication = signal(false);
  readonly publicationErrorMessage = signal('');
  readonly publicationSuccessMessage = signal('');
  readonly isUnpublishConfirmationOpen = signal(false);
  readonly isSavingInformation = signal(false);
  readonly informationErrorMessage = signal('');
  readonly informationSuccessMessage = signal('');
  readonly isChangingSlug = signal(false);
  readonly slugErrorMessage = signal('');
  readonly slugSuccessMessage = signal('');

  readonly salonForm = this.formBuilder.nonNullable.group({
    name: ['', [Validators.required, Validators.maxLength(150), Validators.pattern(/\S/)]],
    phoneNumber: ['', Validators.maxLength(30)],
    email: ['', [Validators.email, Validators.maxLength(254)]],
    address: ['', Validators.maxLength(300)],
    description: ['', Validators.maxLength(1000)]
  });

  readonly slugForm = this.formBuilder.nonNullable.group({
    slug: [
      '',
      [
        Validators.required,
        Validators.maxLength(100),
        Validators.pattern(/^[a-z0-9]+(?:-[a-z0-9]+)*$/)
      ]
    ]
  });

  ngOnInit(): void {
    this.loadSalon();
  }

  get publicSalonUrl(): string {
    return `https://salonsaas-web.onrender.com/salon/${this.currentSlug()}`;
  }

  loadSalon(): void {
    this.isLoading.set(true);
    this.loadErrorMessage.set('');

    this.salonService.getMySalon()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: salon => {
          this.currentSlug.set(salon.slug);
          this.isPublished.set(salon.isPublished);
          this.salonForm.patchValue({
            name: salon.name,
            phoneNumber: salon.phoneNumber ?? '',
            email: salon.email ?? '',
            address: salon.address ?? '',
            description: salon.description ?? ''
          });
        },
        error: (error: unknown) => {
          this.loadErrorMessage.set(
            this.getHttpErrorMessage(
              error,
              'Impossible de charger les informations de votre salon.'
            )
          );
        }
      });
  }

  publishSalon(): void {
    this.changePublication(true);
  }

  requestUnpublishConfirmation(): void {
    this.publicationErrorMessage.set('');
    this.publicationSuccessMessage.set('');
    this.isUnpublishConfirmationOpen.set(true);
  }

  cancelUnpublish(): void {
    if (this.isChangingPublication()) {
      return;
    }

    this.isUnpublishConfirmationOpen.set(false);
    this.publicationErrorMessage.set('');
  }

  confirmUnpublish(): void {
    if (!this.isUnpublishConfirmationOpen()) {
      return;
    }

    this.changePublication(false);
  }

  saveInformation(): void {
    this.informationErrorMessage.set('');
    this.informationSuccessMessage.set('');

    if (this.salonForm.invalid) {
      this.salonForm.markAllAsTouched();
      return;
    }

    const values = this.salonForm.getRawValue();
    const request: UpdateSalonRequest = {
      name: values.name.trim(),
      phoneNumber: this.toNullable(values.phoneNumber),
      email: this.toNullable(values.email),
      address: this.toNullable(values.address),
      description: this.toNullable(values.description)
    };

    this.isSavingInformation.set(true);
    this.salonService.updateSalon(request)
      .pipe(finalize(() => this.isSavingInformation.set(false)))
      .subscribe({
        next: () => this.informationSuccessMessage.set(
          'Les informations du salon ont été enregistrées.'
        ),
        error: (error: unknown) => {
          this.informationErrorMessage.set(
            this.getHttpErrorMessage(
              error,
              'Impossible d’enregistrer les informations du salon.'
            )
          );
        }
      });
  }

  changeSlug(): void {
    this.slugErrorMessage.set('');
    this.slugSuccessMessage.set('');

    if (this.slugForm.invalid) {
      this.slugForm.markAllAsTouched();
      return;
    }

    const request: ChangeSalonSlugRequest = {
      slug: this.slugForm.controls.slug.value
    };

    this.isChangingSlug.set(true);
    this.salonService.changeSalonSlug(request)
      .pipe(finalize(() => this.isChangingSlug.set(false)))
      .subscribe({
        next: () => {
          this.currentSlug.set(request.slug);
          this.clearPublicLinkMessages();
          this.slugSuccessMessage.set('Le slug du salon a été modifié.');
        },
        error: (error: unknown) => {
          this.slugErrorMessage.set(
            this.getSlugErrorMessage(error)
          );
        }
      });
  }

  clearInformationMessages(): void {
    this.informationErrorMessage.set('');
    this.informationSuccessMessage.set('');
  }

  clearSlugMessages(): void {
    this.slugErrorMessage.set('');
    this.slugSuccessMessage.set('');
  }

  async copyPublicSalonLink(): Promise<void> {
    this.clearPublicLinkMessages();

    if (!this.isPublished()) {
      return;
    }

    if (!navigator.clipboard?.writeText) {
      this.publicLinkErrorMessage.set(
        'La copie dans le presse-papiers n’est pas disponible dans ce navigateur.'
      );
      return;
    }

    try {
      await navigator.clipboard.writeText(this.publicSalonUrl);
      this.publicLinkSuccessMessage.set('Le lien public a été copié.');
    } catch {
      this.publicLinkErrorMessage.set(
        'Impossible de copier le lien. Vous pouvez le sélectionner et le copier manuellement.'
      );
    }
  }

  clearPublicLinkMessages(): void {
    this.publicLinkErrorMessage.set('');
    this.publicLinkSuccessMessage.set('');
  }

  private changePublication(isPublished: boolean): void {
    if (this.isChangingPublication() || this.isPublished() === isPublished) {
      return;
    }

    this.publicationErrorMessage.set('');
    this.publicationSuccessMessage.set('');
    this.clearPublicLinkMessages();
    this.isChangingPublication.set(true);

    this.salonService.changePublication(isPublished)
      .pipe(finalize(() => this.isChangingPublication.set(false)))
      .subscribe({
        next: () => {
          this.isPublished.set(isPublished);
          this.isUnpublishConfirmationOpen.set(false);
          this.publicationSuccessMessage.set(
            isPublished
              ? 'Votre salon a été publié.'
              : 'Votre salon a été dépublié.'
          );
        },
        error: (error: unknown) => {
          this.publicationErrorMessage.set(
            this.getPublicationErrorMessage(error)
          );
        }
      });
  }

  private toNullable(value: string): string | null {
    const trimmed = value.trim();
    return trimmed.length > 0 ? trimmed : null;
  }

  private getHttpErrorMessage(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse && error.status === 0) {
      return 'Le serveur est injoignable. Vérifiez votre connexion et réessayez.';
    }

    return fallback;
  }

  private getPublicationErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      const body: unknown = error.error;

      if (typeof body === 'object' && body !== null) {
        const response = body as {
          message?: unknown;
          detail?: unknown;
          title?: unknown;
        };
        const message = response.message ?? response.detail ?? response.title;

        if (typeof message === 'string') {
          return message;
        }
      }

      if (error.status === 409) {
        return 'Le salon ne peut pas être publié dans son état actuel.';
      }
    }

    return this.getHttpErrorMessage(
      error,
      'Impossible de modifier le statut de publication du salon.'
    );
  }

  private getSlugErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 409) {
        return 'Ce slug est déjà utilisé. Choisissez-en un autre.';
      }

      if (error.status === 400) {
        return 'Le slug est invalide. Utilisez uniquement des minuscules, des chiffres et des tirets.';
      }
    }

    return this.getHttpErrorMessage(
      error,
      'Impossible de modifier le slug du salon.'
    );
  }
}
