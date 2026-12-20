
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { BookingSessionService } from '../../features/public-booking/services/booking-session.service';

export const publicSalonGuard: CanActivateFn = (route) => {
  const bookingSession = inject(BookingSessionService);
  const router = inject(Router);

  const slug = route.paramMap.get('slug');

  if (slug) {
    bookingSession.setSalonSlug(slug);
  }

  return bookingSession.salonSlug
    ? true
    : router.createUrlTree(['/login']);
};
