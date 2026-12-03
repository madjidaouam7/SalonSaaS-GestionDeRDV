import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnDestroy, OnInit, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Subscription, from, of } from 'rxjs';
import { catchError, finalize, map, mergeMap } from 'rxjs/operators';

import { AvailableAppointmentSlotResponse } from '../../models/public-booking.models';
import { BookingSessionService } from '../../services/booking-session.service';
import { PublicBookingService } from '../../services/public-booking.service';

type DayAvailabilityState =
  | 'loading'
  | 'available'
  | 'unavailable'
  | 'error'
  | 'outside-range';

interface CalendarDay {
  date: string;
  dayNumber: number;
  availability: DayAvailabilityState;
  selected: boolean;
  disabled: boolean;
}

interface CalendarMonth {
  year: number;
  month: number;
}

type AvailabilityRequestResult =
  | { date: string; slots: AvailableAppointmentSlotResponse[] }
  | { date: string; error: unknown };

const BOOKING_TIME_ZONE = 'Africa/Algiers';
const MAX_PARALLEL_AVAILABILITY_REQUESTS = 4;

@Component({
  selector: 'app-date-time-selection',
  standalone: true,
  templateUrl: './date-time-selection.component.html',
  styleUrl: './date-time-selection.component.scss'
})
export class DateTimeSelectionComponent implements OnInit, OnDestroy {
  private readonly publicBookingService = inject(PublicBookingService);
  private readonly bookingSession = inject(BookingSessionService);
  private readonly router = inject(Router);

  private readonly today = this.getTodayInAlgiers();
  private readonly maximumDate = this.addOneCalendarMonth(this.today);
  private availabilitySubscription: Subscription | null = null;

  readonly weekdays = ['Lun', 'Mar', 'Mer', 'Jeu', 'Ven', 'Sam', 'Dim'];
  readonly displayedMonth = signal<CalendarMonth>(this.getInitialMonth());
  readonly isLoadingAvailability = signal(false);
  readonly availabilityError = signal('');
  readonly dayAvailability = signal<Record<string, DayAvailabilityState>>({});
  readonly slotsByDate = signal<Record<string, AvailableAppointmentSlotResponse[]>>({});

  readonly selectedDate = computed(
    () => this.bookingSession.state().selectedDate
  );
  readonly selectedStartAt = computed(
    () => this.bookingSession.state().selectedStartAt
  );
  readonly hasBookingContext = computed(() => {
    const state = this.bookingSession.state();
    return state.selectedServiceIds.length > 0 && state.selectedEmployeeId !== null;
  });
  readonly monthLabel = computed(() => {
    const { year, month } = this.displayedMonth();
    return new Intl.DateTimeFormat('fr-FR', {
      month: 'long',
      year: 'numeric',
      timeZone: 'UTC'
    }).format(new Date(Date.UTC(year, month - 1, 1, 12)));
  });
  readonly canGoToPreviousMonth = computed(() =>
    this.monthIndex(this.displayedMonth()) > this.monthIndex(this.monthOf(this.today))
  );
  readonly canGoToNextMonth = computed(() =>
    this.monthIndex(this.displayedMonth()) < this.monthIndex(this.monthOf(this.maximumDate))
  );
  readonly calendarCells = computed<Array<CalendarDay | null>>(() => {
    const { year, month } = this.displayedMonth();
    const firstWeekday = new Date(Date.UTC(year, month - 1, 1)).getUTCDay();
    const leadingEmptyCells = (firstWeekday + 6) % 7;
    const daysInMonth = new Date(Date.UTC(year, month, 0)).getUTCDate();
    const statuses = this.dayAvailability();
    const selectedDate = this.selectedDate();
    const cells: Array<CalendarDay | null> = Array.from(
      { length: leadingEmptyCells },
      () => null
    );

    for (let dayNumber = 1; dayNumber <= daysInMonth; dayNumber += 1) {
      const date = this.makeDateKey(year, month, dayNumber);
      const inBookingRange = date >= this.today && date <= this.maximumDate;
      const availability = inBookingRange
        ? statuses[date] ?? 'loading'
        : 'outside-range';

      cells.push({
        date,
        dayNumber,
        availability,
        selected: date === selectedDate,
        disabled: availability !== 'available'
      });
    }

    while (cells.length % 7 !== 0) {
      cells.push(null);
    }

    return cells;
  });
  readonly selectedAvailableSlots = computed(() => {
    const date = this.selectedDate();
    if (!date) {
      return [];
    }

    return (this.slotsByDate()[date] ?? [])
      .filter(slot => slot.isAvailable)
      .sort((left, right) => left.startAt.localeCompare(right.startAt));
  });
  readonly noAvailableDays = computed(() => {
    if (this.isLoadingAvailability() || this.availabilityError()) {
      return false;
    }

    const inRangeDays = this.calendarCells()
      .filter((day): day is CalendarDay => day !== null && day.availability !== 'outside-range');

    return inRangeDays.length > 0 &&
      inRangeDays.every(day => day.availability === 'unavailable');
  });
  readonly hasValidSelection = computed(() => {
    const date = this.selectedDate();
    const startAt = this.selectedStartAt();

    return Boolean(
      date &&
      startAt &&
      this.dayAvailability()[date] === 'available' &&
      this.selectedAvailableSlots().some(slot => slot.startAt === startAt)
    );
  });

  ngOnInit(): void {
    const selectedDate = this.selectedDate();
    if (selectedDate && (selectedDate < this.today || selectedDate > this.maximumDate)) {
      this.bookingSession.setSelectedDate(null);
    }

    if (this.hasBookingContext()) {
      this.loadMonthAvailability();
    } else {
      this.isLoadingAvailability.set(false);
    }
  }

  ngOnDestroy(): void {
    this.availabilitySubscription?.unsubscribe();
  }

  changeMonth(offset: -1 | 1): void {
    if (offset === -1 && !this.canGoToPreviousMonth()) {
      return;
    }

    if (offset === 1 && !this.canGoToNextMonth()) {
      return;
    }

    const current = this.displayedMonth();
    const nextMonth = new Date(Date.UTC(current.year, current.month - 1 + offset, 1));
    this.displayedMonth.set({
      year: nextMonth.getUTCFullYear(),
      month: nextMonth.getUTCMonth() + 1
    });
    this.loadMonthAvailability();
  }

  selectDate(date: string): void {
    if (this.dayAvailability()[date] !== 'available') {
      return;
    }

    this.bookingSession.setSelectedDate(date);
  }

  selectSlot(slot: AvailableAppointmentSlotResponse): void {
    if (slot.isAvailable && this.selectedDate()) {
      this.bookingSession.setSelectedStartAt(slot.startAt);
    }
  }

  retryAvailability(): void {
    this.loadMonthAvailability();
  }

  returnToBarberSelection(): void {
    void this.router.navigate(['/booking/barber'], {
      queryParamsHandling: 'preserve'
    });
  }

  continueToCustomerDetails(): void {
    if (!this.hasValidSelection()) {
      return;
    }

    void this.router.navigate(['/booking/customer'], {
      queryParamsHandling: 'preserve'
    });
  }

  formatDate(date: string, includeWeekday = false): string {
    const [year, month, day] = this.dateParts(date);
    return new Intl.DateTimeFormat('fr-FR', {
      ...(includeWeekday ? { weekday: 'long' as const } : {}),
      day: 'numeric',
      month: 'long',
      timeZone: BOOKING_TIME_ZONE
    }).format(new Date(Date.UTC(year, month - 1, day, 12)));
  }

  formatSlotTime(startAt: string): string {
    return new Intl.DateTimeFormat('fr-FR', {
      hour: '2-digit',
      minute: '2-digit',
      timeZone: BOOKING_TIME_ZONE
    }).format(new Date(startAt));
  }

  private loadMonthAvailability(): void {
    this.availabilitySubscription?.unsubscribe();
    this.availabilityError.set('');

    const session = this.bookingSession.state();
    const employeeId = session.selectedEmployeeId;
    if (!employeeId || session.selectedServiceIds.length === 0) {
      this.isLoadingAvailability.set(false);
      return;
    }

    const dates = this.getDatesToRequest(this.displayedMonth());
    const nextStatuses: Record<string, DayAvailabilityState> = {};
    for (const date of dates) {
      nextStatuses[date] = 'loading';
    }
    this.dayAvailability.update(statuses => ({
      ...statuses,
      ...nextStatuses
    }));

    if (dates.length === 0) {
      this.isLoadingAvailability.set(false);
      return;
    }

    this.isLoadingAvailability.set(true);
    this.availabilitySubscription = from(dates)
      .pipe(
        mergeMap(
          date =>
            this.publicBookingService
              .getAvailableSlots(
                employeeId,
                session.selectedServiceIds,
                date
              )
              .pipe(
                map(slots => ({ date, slots }) as AvailabilityRequestResult),
                catchError(error =>
                  of({ date, error } as AvailabilityRequestResult)
                )
              ),
          MAX_PARALLEL_AVAILABILITY_REQUESTS
        ),
        finalize(() => this.isLoadingAvailability.set(false))
      )
      .subscribe({
        next: result => {
          if ('error' in result) {
            this.dayAvailability.update(statuses => ({
              ...statuses,
              [result.date]: 'error'
            }));
            this.availabilityError.set(this.getErrorMessage(result.error));
            return;
          }

          this.slotsByDate.update(slotsByDate => ({
            ...slotsByDate,
            [result.date]: result.slots
          }));

          const isDayAvailable = result.slots.some(slot => slot.isAvailable);
          this.dayAvailability.update(statuses => ({
            ...statuses,
            [result.date]: isDayAvailable ? 'available' : 'unavailable'
          }));
          this.reconcileSelectedSlot(result.date, result.slots);
        },
        error: error => {
          this.availabilityError.set(this.getErrorMessage(error));
        }
      });
  }

  private getDatesToRequest(month: CalendarMonth): string[] {
    const daysInMonth = new Date(Date.UTC(month.year, month.month, 0)).getUTCDate();
    const dates: string[] = [];

    for (let day = 1; day <= daysInMonth; day += 1) {
      const date = this.makeDateKey(month.year, month.month, day);
      if (date >= this.today && date <= this.maximumDate) {
        dates.push(date);
      }
    }

    return dates;
  }

  private reconcileSelectedSlot(
    date: string,
    slots: AvailableAppointmentSlotResponse[]
  ): void {
    const session = this.bookingSession.state();
    if (session.selectedDate !== date || !session.selectedStartAt) {
      return;
    }

    const selectedSlotStillAvailable = slots.some(
      slot => slot.isAvailable && slot.startAt === session.selectedStartAt
    );
    if (!selectedSlotStillAvailable) {
      this.bookingSession.setSelectedStartAt(null);
    }
  }

  private getErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 0) {
        return 'Impossible de contacter le serveur. Vérifiez votre connexion puis réessayez.';
      }

      if (error.status === 404 || error.status === 409) {
        return 'Les disponibilités ne sont plus accessibles pour ces prestations et cet employé.';
      }
    }

    return 'Certaines disponibilités ne peuvent pas être chargées pour le moment.';
  }

  private getTodayInAlgiers(): string {
    const parts = new Intl.DateTimeFormat('en-CA', {
      timeZone: BOOKING_TIME_ZONE,
      year: 'numeric',
      month: '2-digit',
      day: '2-digit'
    }).formatToParts(new Date());
    const partValues = Object.fromEntries(
      parts.map(part => [part.type, part.value])
    );

    return `${partValues['year']}-${partValues['month']}-${partValues['day']}`;
  }

  private addOneCalendarMonth(date: string): string {
    const [year, month, day] = this.dateParts(date);
    const targetMonth = month === 12 ? 1 : month + 1;
    const targetYear = month === 12 ? year + 1 : year;
    const lastDayOfTargetMonth = new Date(
      Date.UTC(targetYear, targetMonth, 0)
    ).getUTCDate();

    return this.makeDateKey(targetYear, targetMonth, Math.min(day, lastDayOfTargetMonth));
  }

  private getInitialMonth(): CalendarMonth {
    const selectedDate = this.bookingSession.state().selectedDate;
    if (selectedDate && selectedDate >= this.today && selectedDate <= this.maximumDate) {
      return this.monthOf(selectedDate);
    }

    return this.monthOf(this.today);
  }

  private monthOf(date: string): CalendarMonth {
    const [year, month] = this.dateParts(date);
    return { year, month };
  }

  private monthIndex(month: CalendarMonth): number {
    return month.year * 12 + month.month - 1;
  }

  private dateParts(date: string): [number, number, number] {
    const [year, month, day] = date.split('-').map(Number);
    return [year, month, day];
  }

  private makeDateKey(year: number, month: number, day: number): string {
    return [
      year.toString().padStart(4, '0'),
      month.toString().padStart(2, '0'),
      day.toString().padStart(2, '0')
    ].join('-');
  }
}
