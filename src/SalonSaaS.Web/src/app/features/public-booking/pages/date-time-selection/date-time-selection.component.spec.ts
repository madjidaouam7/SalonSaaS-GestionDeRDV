import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';

import { BookingSessionState } from '../../services/booking-session.service';
import { BookingSessionService } from '../../services/booking-session.service';
import { PublicBookingService } from '../../services/public-booking.service';
import { DateTimeSelectionComponent } from './date-time-selection.component';

describe('DateTimeSelectionComponent', () => {
  const date = '2030-01-03';
  const now = Date.parse(`${date}T09:00:00Z`);
  const pastSlot = { startAt: `${date}T08:45:00Z`, endAt: `${date}T09:30:00Z`, isAvailable: false };
  const shortLeadSlot = { startAt: `${date}T09:20:00Z`, endAt: `${date}T10:35:00Z`, isAvailable: true };
  const reservedSlot = { startAt: `${date}T10:00:00Z`, endAt: `${date}T11:15:00Z`, isAvailable: false };
  const availableSlot = { startAt: `${date}T11:00:00Z`, endAt: `${date}T12:15:00Z`, isAvailable: true };

  let component: DateTimeSelectionComponent;
  let sessionState: ReturnType<typeof signal<BookingSessionState>>;
  let navigate: ReturnType<typeof vi.fn>;

  afterEach(() => vi.restoreAllMocks());

  beforeEach(() => {
    vi.spyOn(Date, 'now').mockReturnValue(now);

    sessionState = signal<BookingSessionState>({
      salonSlug: 'demo',
      activeCategoryId: null,
      selectedServiceIds: ['service-1', 'service-2'],
      selectedEmployeeId: 'employee-1',
      selectedDate: date,
      selectedStartAt: null,
      customerDetails: null
    });
    const bookingSession = {
      state: sessionState.asReadonly(),
      get salonSlug() {
        return sessionState().salonSlug;
      },
      setSelectedDate: (selectedDate: string | null) => sessionState.update(state => ({
        ...state,
        selectedDate,
        selectedStartAt: null
      })),
      setSelectedStartAt: (selectedStartAt: string | null) => sessionState.update(state => ({
        ...state,
        selectedStartAt
      }))
    };
    navigate = vi.fn().mockResolvedValue(true);

    TestBed.configureTestingModule({
      providers: [
        { provide: PublicBookingService, useValue: {} },
        { provide: BookingSessionService, useValue: bookingSession },
        { provide: Router, useValue: { navigate } }
      ]
    });

    component = TestBed.runInInjectionContext(() => new DateTimeSelectionComponent());
    component.currentTimeMs.set(now);
    component.dayAvailability.set({ [date]: 'available' });
    component.slotsByDate.set({
      [date]: [pastSlot, shortLeadSlot, reservedSlot, availableSlot]
    });
  });

  it('keeps returned slots visible and identifies past and backend-unavailable states', () => {
    expect(component.selectedDaySlots()).toHaveLength(4);
    expect(component.getSlotStatus(pastSlot)).toBe('past');
    expect(component.getSlotStatus(shortLeadSlot)).toBe('available');
    expect(component.getSlotStatus(reservedSlot)).toBe('unavailable');
    expect(component.getSlotStatus(availableSlot)).toBe('available');
    expect(component.isSlotSelectable(shortLeadSlot)).toBe(true);
    expect(component.isSlotSelectable(reservedSlot)).toBe(false);
    expect(component.isSlotSelectable(availableSlot)).toBe(true);
  });

  it('only selects a slot that is available and has not passed', () => {
    component.selectSlot(reservedSlot);
    expect(sessionState().selectedStartAt).toBeNull();

    component.selectSlot(availableSlot);
    expect(sessionState().selectedStartAt).toBe(availableSlot.startAt);
  });

  it('allows continuation to customer details after selecting a valid slot', () => {
    component.selectSlot(availableSlot);
    expect(component.hasValidSelection()).toBe(true);

    component.continueToCustomerDetails();

    expect(navigate).toHaveBeenCalledWith(
      ['/salon', 'demo', 'booking', 'customer'],
      { queryParamsHandling: 'preserve' }
    );
  });

  it('allows selecting a slot starting exactly at the current time', () => {
    const currentSlot = {
      startAt: `${date}T09:00:00Z`,
      endAt: `${date}T09:45:00Z`,
      isAvailable: true
    };

    expect(component.getSlotStatus(currentSlot)).toBe('available');
    expect(component.isSlotSelectable(currentSlot)).toBe(true);
  });

  it('rejects a slot that has passed since the last clock refresh', () => {
    const soonSlot = {
      startAt: `${date}T09:01:00Z`,
      endAt: `${date}T09:46:00Z`,
      isAvailable: true
    };
    component.slotsByDate.set({ [date]: [soonSlot] });
    component.selectDate(date);
    vi.spyOn(Date, 'now').mockReturnValue(now + 60_001);

    component.selectSlot(soonSlot);

    expect(sessionState().selectedStartAt).toBeNull();
  });

  it('rejects a selected slot that passes before continuing', () => {
    const soonSlot = {
      startAt: `${date}T09:01:00Z`,
      endAt: `${date}T09:46:00Z`,
      isAvailable: true
    };
    component.slotsByDate.set({ [date]: [soonSlot] });
    component.selectDate(date);
    component.selectSlot(soonSlot);
    expect(sessionState().selectedStartAt).toBe(soonSlot.startAt);

    vi.spyOn(Date, 'now').mockReturnValue(now + 60_001);
    component.continueToCustomerDetails();

    expect(component.hasValidSelection()).toBe(false);
    expect(navigate).not.toHaveBeenCalled();
  });
});
