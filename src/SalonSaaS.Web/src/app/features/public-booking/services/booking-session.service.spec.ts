import { TestBed } from '@angular/core/testing';

import { BookingSessionService } from './booking-session.service';

describe('BookingSessionService', () => {
  let bookingSession: BookingSessionService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [BookingSessionService]
    });

    bookingSession = TestBed.inject(BookingSessionService);
    bookingSession.setSalonSlug('demo');
  });

  it('retains the active category when booking selections change', () => {
    bookingSession.setActiveCategoryId('category-1');
    bookingSession.setSelectedServiceIds(['service-1']);
    bookingSession.setSelectedEmployeeId('employee-1');

    expect(bookingSession.state().activeCategoryId).toBe('category-1');
  });

  it('clears the active category when the salon changes', () => {
    bookingSession.setActiveCategoryId('category-1');

    bookingSession.setSalonSlug('another-salon');

    expect(bookingSession.state().activeCategoryId).toBeNull();
  });
});
