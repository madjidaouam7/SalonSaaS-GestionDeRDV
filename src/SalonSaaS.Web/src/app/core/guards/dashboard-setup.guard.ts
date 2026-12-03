import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { map } from 'rxjs';

import { SalonService } from '../../features/salons/services/salon.service';
import { SetupAssistantStatus } from '../../features/salons/models/salon.models';

export const dashboardSetupGuard: CanActivateFn = () => {
  const salonService = inject(SalonService);
  const router = inject(Router);

  return salonService.getMySalon().pipe(
    map(salon => {
      switch (salon.setupAssistantStatus) {
        case SetupAssistantStatus.NotStarted:
          return router.createUrlTree(['/setup']);

        case SetupAssistantStatus.InProgress:
          return salon.isSetupDeferred
            ? true
            : router.createUrlTree(['/setup']);

        case SetupAssistantStatus.Completed:
          return true;

        default:
          throw new Error(
            `Statut de configuration inconnu : ${salon.setupAssistantStatus}`
          );
      }
    })
  );
};
