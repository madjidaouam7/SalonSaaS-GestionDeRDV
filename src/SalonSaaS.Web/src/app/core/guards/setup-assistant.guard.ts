import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { map, of, switchMap } from 'rxjs';

import { SalonService } from '../../features/salons/services/salon.service';
import {
  SetupAssistantProgressAction,
  SetupAssistantStatus
} from '../../features/salons/models/salon.models';

export const setupAssistantGuard: CanActivateFn = () => {
  const salonService = inject(SalonService);
  const router = inject(Router);

  return salonService.getMySalon().pipe(
    switchMap(salon => {
      switch (salon.setupAssistantStatus) {
        case SetupAssistantStatus.NotStarted:
          return salonService
            .updateSetupAssistantProgress(SetupAssistantProgressAction.Start)
            .pipe(map(() => true));

        case SetupAssistantStatus.InProgress:
          if (!salon.isSetupDeferred) {
            return of(true);
          }

          return salonService
            .updateSetupAssistantProgress(SetupAssistantProgressAction.Resume)
            .pipe(map(() => true));

        case SetupAssistantStatus.Completed:
          return of(router.createUrlTree(['/dashboard']));

        default:
          throw new Error(
            `Statut de configuration inconnu : ${salon.setupAssistantStatus}`
          );
      }
    })
  );
};
