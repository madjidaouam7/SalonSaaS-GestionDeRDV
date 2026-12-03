import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { BookingSessionService } from '../../features/public-booking/services/booking-session.service';

export const publicSalonGuard: CanActivateFn = () => {
  const bookingSession = inject(BookingSessionService);
  const router = inject(Router);

  return bookingSession.salonSlug
    ? true
    : router.createUrlTree(['/login']);
};
