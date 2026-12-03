import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, output, signal } from '@angular/core';
import { finalize } from 'rxjs';

import { SalonInformationComponent } from '../../../salons/components/salon-information/salon-information.component';
import { SalonService } from '../../../salons/services/salon.service';
import { ServiceCategoriesComponent } from '../../../service-categories/components/service-categories/service-categories.component';
import {
  SetupAssistantProgressAction,
  SetupAssistantStep
} from '../../../salons/models/salon.models';

interface SetupAssistantStepDefinition {
  value: SetupAssistantStep;
  title: string;
  description: string;
}

@Component({
  selector: 'app-setup-assistant',
  standalone: true,
  imports: [SalonInformationComponent, ServiceCategoriesComponent],
  templateUrl: './setup-assistant.component.html',
  styleUrl: './setup-assistant.component.scss'
})
export class SetupAssistantComponent implements OnInit {
  private readonly salonService = inject(SalonService);

  readonly deferred = output<void>();
  readonly salonInformationStep = SetupAssistantStep.SalonInformation;
  readonly categoriesAndServicesStep = SetupAssistantStep.CategoriesAndServices;
  readonly steps: readonly SetupAssistantStepDefinition[] = [
    {
      value: SetupAssistantStep.Welcome,
      title: 'Bienvenue',
      description: 'Découvrez les étapes pour préparer votre espace de gestion.'
    },
    {
      value: SetupAssistantStep.SalonInformation,
      title: 'Informations du salon',
      description: 'Présentez les informations essentielles de votre salon.'
    },
    {
      value: SetupAssistantStep.CategoriesAndServices,
      title: 'Catégories et prestations',
      description: 'Organisez les prestations proposées par votre barbershop.'
    },
    {
      value: SetupAssistantStep.Employees,
      title: 'Équipe',
      description: 'Ajoutez les coiffeurs et les membres de votre équipe.'
    },
    {
      value: SetupAssistantStep.WorkingHours,
      title: 'Horaires',
      description: 'Indiquez les horaires de votre salon et de votre équipe.'
    },
    {
      value: SetupAssistantStep.Summary,
      title: 'Récapitulatif',
      description: 'Retrouvez les différentes étapes de votre configuration.'
    }
  ];

  readonly currentStep = signal<SetupAssistantStep | null>(null);
  readonly isLoading = signal(true);
  readonly isSavingStep = signal(false);
  readonly isDeferring = signal(false);
  readonly errorMessage = signal('');
  readonly loadErrorMessage = signal('');

  readonly activeStep = computed(() =>
    this.steps.find(step => step.value === this.currentStep()) ?? null
  );

  readonly activeStepIndex = computed(() =>
    this.steps.findIndex(step => step.value === this.currentStep())
  );

  readonly activeStepNumber = computed(() => this.activeStepIndex() + 1);

  readonly progressPercentage = computed(() => {
    const index = this.activeStepIndex();

    return index < 0
      ? 0
      : Math.round(((index + 1) / this.steps.length) * 100);
  });

  ngOnInit(): void {
    this.loadSalon();
  }

  loadSalon(): void {
    this.currentStep.set(null);
    this.errorMessage.set('');
    this.loadErrorMessage.set('');
    this.isLoading.set(true);

    this.salonService.getMySalon()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: salon => {
          const step = salon.currentSetupStep;

          if (step === null || !this.steps.some(item => item.value === step)) {
            this.loadErrorMessage.set('Impossible de déterminer l’étape actuelle de configuration.');
            return;
          }

          this.currentStep.set(step);
        },
        error: (error: unknown) => {
          this.loadErrorMessage.set(
            this.getHttpErrorMessage(
              error,
              'Impossible de charger la configuration de votre salon.'
            )
          );
        }
      });
  }

  selectStep(step: SetupAssistantStep): void {
    if (
      this.isLoading() ||
      this.isSavingStep() ||
      this.isDeferring() ||
      this.currentStep() === step
    ) {
      return;
    }

    this.errorMessage.set('');
    this.isSavingStep.set(true);

    this.salonService
      .updateSetupAssistantProgress(SetupAssistantProgressAction.ChangeStep, step)
      .pipe(finalize(() => this.isSavingStep.set(false)))
      .subscribe({
        next: () => this.currentStep.set(step),
        error: (error: unknown) => {
          this.errorMessage.set(
            this.getHttpErrorMessage(
              error,
              'Impossible d’enregistrer cette étape. Veuillez réessayer.'
            )
          );
        }
      });
  }

  deferSetup(): void {
    if (this.isLoading() || this.isSavingStep() || this.isDeferring()) {
      return;
    }

    this.errorMessage.set('');
    this.isDeferring.set(true);

    this.salonService
      .updateSetupAssistantProgress(SetupAssistantProgressAction.Defer)
      .pipe(finalize(() => this.isDeferring.set(false)))
      .subscribe({
        next: () => this.deferred.emit(),
        error: (error: unknown) => {
          this.errorMessage.set(
            this.getHttpErrorMessage(
              error,
              'Impossible de reporter la configuration. Veuillez réessayer.'
            )
          );
        }
      });
  }

  private getHttpErrorMessage(error: unknown, fallback: string): string {
    if (error instanceof HttpErrorResponse && error.status === 0) {
      return 'Le serveur est injoignable. Vérifiez votre connexion et réessayez.';
    }

    return fallback;
  }
}
