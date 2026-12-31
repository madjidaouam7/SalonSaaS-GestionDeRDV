import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnDestroy, OnInit, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Subscription, from, interval, of } from 'rxjs';
import { catchError, finalize, map, mergeMap } from 'rxjs/operators';

import { SalonDateTimeService } from '../../../../core/services/salon-date-time.service';
import { BookingHeaderComponent } from '../../components/booking-header/booking-header.component';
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

const MAX_PARALLEL_AVAILABILITY_REQUESTS = 4;
const MINIMUM_BOOKING_LEAD_MS = 0;
const CLOCK_REFRESH_INTERVAL_MS = 15 * 1000;

@Component({
  selector: 'app-date-time-selection',
  standalone: true,
  imports: [BookingHeaderComponent],
  templateUrl: './date-time-selection.component.html',
  styleUrl: './date-time-selection.component.scss'
})
export class DateTimeSelectionComponent implements OnInit, OnDestroy {
  private readonly publicBookingService = inject(PublicBookingService);
  private readonly bookingSession = inject(BookingSessionService);
  private readonly router = inject(Router);
  private readonly salonDateTime = inject(SalonDateTimeService);

  private today = this.getTodayInAlgiers();
  private maximumDate = this.addOneCalendarMonth(this.today);
  private availabilitySubscription: Subscription | null = null;
  private currentTimeSubscription: Subscription | null = null;

  readonly weekdays = ['Lun', 'Mar', 'Mer', 'Jeu', 'Ven', 'Sam', 'Dim'];
  readonly currentTimeMs = signal(Date.now());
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
    return this.salonDateTime.formatCalendarMonth(year, month);
  });
  readonly canGoToPreviousMonth = computed(() =>
    this.monthIndex(this.displayedMonth()) > this.monthIndex(this.monthOf(this.today))
  );
  readonly canGoToNextMonth = computed(() =>
    this.monthIndex(this.displayedMonth()) < this.monthIndex(this.monthOf(this.maximumDate))
  );
  readonly calendarCells = computed<Array<CalendarDay | null>>(() => {
    const { year, month } = this.displayedMonth();
    const firstWeekday = this.salonDateTime.dayOfWeek(this.makeDateKey(year, month, 1));
    const leadingEmptyCells = (firstWeekday + 6) % 7;
    const daysInMonth = this.salonDateTime.daysInMonth(year, month);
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
  readonly selectedDaySlots = computed(() => {
    const date = this.selectedDate();
    if (!date) {
      return [];
    }

    return [...(this.slotsByDate()[date] ?? [])]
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
  readonly hasValidSelection = computed(() =>
    this.hasValidSelectionAt(this.currentTimeMs())
  );

  private hasValidSelectionAt(currentTimeMs: number): boolean {
    const date = this.selectedDate();
    const startAt = this.selectedStartAt();

    return Boolean(
      date &&
      startAt &&
      this.dayAvailability()[date] === 'available' &&
      this.selectedDaySlots().some(
        slot => slot.startAt === startAt && this.isSlotSelectableAt(slot, currentTimeMs)
      )
    );
  }

  ngOnInit(): void {
    this.currentTimeSubscription = interval(CLOCK_REFRESH_INTERVAL_MS)
      .subscribe(() => this.refreshCurrentTime());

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
    this.currentTimeSubscription?.unsubscribe();
  }

  changeMonth(offset: -1 | 1): void {
    if (offset === -1 && !this.canGoToPreviousMonth()) {
      return;
    }

    if (offset === 1 && !this.canGoToNextMonth()) {
      return;
    }

    const current = this.displayedMonth();
    const nextMonth = this.monthOf(
      this.salonDateTime.addCalendarMonths(
        this.makeDateKey(current.year, current.month, 1),
        offset
      )
    );
    this.displayedMonth.set({
      year: nextMonth.year,
      month: nextMonth.month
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
    const currentTimeMs = Date.now();
    this.currentTimeMs.set(currentTimeMs);

    if (this.isSlotSelectableAt(slot, currentTimeMs) && this.selectedDate()) {
      this.bookingSession.setSelectedStartAt(slot.startAt);
    }
  }

  isSlotPast(slot: AvailableAppointmentSlotResponse): boolean {
    return Date.parse(slot.startAt) < Date.now();
  }

  isSlotSelectable(slot: AvailableAppointmentSlotResponse): boolean {
    return this.isSlotSelectableAt(slot, Date.now());
  }

  getSlotStatus(slot: AvailableAppointmentSlotResponse): 'available' | 'past' | 'unavailable' {
    if (this.isSlotPast(slot)) {
      return 'past';
    }

    return this.isSlotSelectable(slot) ? 'available' : 'unavailable';
  }

  getSlotAriaLabel(slot: AvailableAppointmentSlotResponse): string {
    const status = this.getSlotStatus(slot);
    const statusLabel = status === 'past'
      ? 'heure passée'
      : status === 'available'
        ? 'disponible'
        : 'indisponible';

    return `${this.formatSlotTime(slot.startAt)}, ${statusLabel}`;
  }

  retryAvailability(): void {
    this.loadMonthAvailability();
  }

  returnToBarberSelection(): void {
    const salonSlug = this.bookingSession.salonSlug;

    if (!salonSlug) {
      return;
    }

    void this.router.navigate(['/salon', salonSlug, 'booking', 'barber'], {
      queryParamsHandling: 'preserve'
    });
  }

  continueToCustomerDetails(): void {
    const salonSlug = this.bookingSession.salonSlug;
    const currentTimeMs = Date.now();
    this.currentTimeMs.set(currentTimeMs);

    if (!salonSlug || !this.hasValidSelectionAt(currentTimeMs)) {
      return;
    }

    void this.router.navigate(['/salon', salonSlug, 'booking', 'customer'], {
      queryParamsHandling: 'preserve'
    });
  }

  formatDate(date: string, includeWeekday = false): string {
    return this.salonDateTime.formatDateKey(date, {
      ...(includeWeekday ? { weekday: 'long' as const } : {}),
      day: 'numeric',
      month: 'long'
    });
  }

  formatSlotTime(startAt: string): string {
    return this.salonDateTime.formatTime(startAt);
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

          const hasSlots = result.slots.length > 0;
          this.dayAvailability.update(statuses => ({
            ...statuses,
            [result.date]: hasSlots ? 'available' : 'unavailable'
          }));
          this.reconcileSelectedSlot(result.date, result.slots);
        },
        error: error => {
          this.availabilityError.set(this.getErrorMessage(error));
        }
      });
  }

  private getDatesToRequest(month: CalendarMonth): string[] {
    const daysInMonth = this.salonDateTime.daysInMonth(month.year, month.month);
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
      slot => slot.startAt === session.selectedStartAt && this.isSlotSelectable(slot)
    );
    if (!selectedSlotStillAvailable) {
      this.bookingSession.setSelectedStartAt(null);
    }
  }

  private isSlotSelectableAt(
    slot: AvailableAppointmentSlotResponse,
    currentTimeMs: number
  ): boolean {
    return slot.isAvailable && Date.parse(slot.startAt) >= currentTimeMs;
  }

  private refreshCurrentTime(): void {
    this.currentTimeMs.set(Date.now());

    const updatedToday = this.getTodayInAlgiers();
    if (updatedToday !== this.today) {
      this.today = updatedToday;
      this.maximumDate = this.addOneCalendarMonth(updatedToday);

      const selectedDate = this.selectedDate();
      if (selectedDate && (selectedDate < this.today || selectedDate > this.maximumDate)) {
        this.bookingSession.setSelectedDate(null);
      }

      const displayedMonthIndex = this.monthIndex(this.displayedMonth());
      const todayMonth = this.monthOf(this.today);
      if (
        displayedMonthIndex < this.monthIndex(todayMonth) ||
        displayedMonthIndex > this.monthIndex(this.monthOf(this.maximumDate))
      ) {
        this.displayedMonth.set(todayMonth);
      }

      this.loadMonthAvailability();
      return;
    }

    const date = this.selectedDate();
    const startAt = this.selectedStartAt();
    if (!date || !startAt) {
      return;
    }

    const selectedSlot = (this.slotsByDate()[date] ?? [])
      .find(slot => slot.startAt === startAt);
    if (!selectedSlot || !this.isSlotSelectable(selectedSlot)) {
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
    return this.salonDateTime.todayDateKey();
  }

  private addOneCalendarMonth(date: string): string {
    return this.salonDateTime.addCalendarMonths(date, 1);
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
    return this.salonDateTime.addCalendarDays(
      `${year.toString().padStart(4, '0')}-${month.toString().padStart(2, '0')}-01`,
      day - 1
    );
  }
}
