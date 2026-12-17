import { Injectable } from '@angular/core';

const SALON_TIME_ZONE = 'Africa/Algiers';
const HAS_TIME_ZONE_SUFFIX = /(?:Z|[+-]\d{2}:\d{2})$/i;

@Injectable({ providedIn: 'root' })
export class SalonDateTimeService {
  todayDateKey(): string {
    const parts = new Intl.DateTimeFormat('en-CA', {
      timeZone: SALON_TIME_ZONE,
      year: 'numeric',
      month: '2-digit',
      day: '2-digit'
    }).formatToParts(new Date());

    return this.dateKeyFromParts(parts);
  }

  currentSalonDateTime(): string {
    return this.toSalonLocalDateTime(new Date().toISOString());
  }

  formatDateKey(date: string, options: Intl.DateTimeFormatOptions = {}): string {
    const [year, month, day] = this.dateParts(date);
    return new Intl.DateTimeFormat('fr-FR', {
      ...options,
      timeZone: 'UTC'
    }).format(new Date(Date.UTC(year, month - 1, day, 12)));
  }

  formatCalendarMonth(year: number, month: number): string {
    return new Intl.DateTimeFormat('fr-FR', {
      month: 'long',
      year: 'numeric',
      timeZone: 'UTC'
    }).format(new Date(Date.UTC(year, month - 1, 1, 12)));
  }

  formatInstant(value: string, options: Intl.DateTimeFormatOptions = {}): string {
    const date = this.parseDateTime(value);
    if (!date) {
      return '';
    }

    return new Intl.DateTimeFormat('fr-FR', {
      ...options,
      timeZone: HAS_TIME_ZONE_SUFFIX.test(value) ? SALON_TIME_ZONE : 'UTC'
    }).format(date);
  }

  formatTime(value: string): string {
    return this.formatInstant(value, {
      hour: '2-digit',
      minute: '2-digit',
      hourCycle: 'h23'
    });
  }

  minutesSinceMidnight(value: string): number {
    const time = this.formatTime(value);
    const [hours = '0', minutes = '0'] = time.split(':');
    return Number(hours) * 60 + Number(minutes);
  }

  timeToMinutes(time: string): number {
    const [hours = '0', minutes = '0'] = time.split(':');
    return Number(hours) * 60 + Number(minutes);
  }

  elapsedMinutes(startAt: string, endAt: string): number | null {
    const start = this.parseDateTime(startAt);
    const end = this.parseDateTime(endAt);
    if (!start || !end) {
      return null;
    }

    return (end.getTime() - start.getTime()) / 60_000;
  }

  toSalonLocalDateTime(instant: string): string {
    if (!HAS_TIME_ZONE_SUFFIX.test(instant)) {
      return instant.slice(0, 19);
    }

    const date = new Date(instant);
    if (Number.isNaN(date.getTime())) {
      throw new RangeError(`Instant invalide : ${instant}`);
    }

    const parts = new Intl.DateTimeFormat('en-CA', {
      timeZone: SALON_TIME_ZONE,
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit',
      hourCycle: 'h23'
    }).formatToParts(date);
    const value = (type: string): string =>
      parts.find(part => part.type === type)?.value ?? '';

    return `${value('year')}-${value('month')}-${value('day')}T${value('hour')}:${value('minute')}:${value('second')}`;
  }

  salonLocalDateTimeToUtc(localDateTime: string): string {
    const parts = /^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2}):(\d{2})$/.exec(localDateTime);
    if (!parts) {
      throw new RangeError(`Date/heure locale invalide : ${localDateTime}`);
    }

    const [, yearText, monthText, dayText, hourText, minuteText, secondText] = parts;
    const target = Date.UTC(
      Number(yearText),
      Number(monthText) - 1,
      Number(dayText),
      Number(hourText),
      Number(minuteText),
      Number(secondText)
    );
    const check = new Date(target);
    if (
      check.getUTCFullYear() !== Number(yearText) ||
      check.getUTCMonth() + 1 !== Number(monthText) ||
      check.getUTCDate() !== Number(dayText) ||
      check.getUTCHours() !== Number(hourText) ||
      check.getUTCMinutes() !== Number(minuteText) ||
      check.getUTCSeconds() !== Number(secondText)
    ) {
      throw new RangeError(`Date/heure locale invalide : ${localDateTime}`);
    }

    let timestamp = target;
    for (let attempt = 0; attempt < 4; attempt += 1) {
      const displayedLocal = this.toSalonLocalDateTime(new Date(timestamp).toISOString());
      const displayedParts = /^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2}):(\d{2})$/.exec(displayedLocal);
      if (!displayedParts) {
        throw new RangeError(`Impossible de convertir l'heure locale : ${localDateTime}`);
      }

      const [, displayedYear, displayedMonth, displayedDay, displayedHour, displayedMinute, displayedSecond] = displayedParts;
      const displayedAsUtc = Date.UTC(
        Number(displayedYear),
        Number(displayedMonth) - 1,
        Number(displayedDay),
        Number(displayedHour),
        Number(displayedMinute),
        Number(displayedSecond)
      );
      const correction = target - displayedAsUtc;
      if (correction === 0) {
        return new Date(timestamp).toISOString();
      }

      timestamp += correction;
    }

    throw new RangeError(`Impossible de convertir l'heure locale : ${localDateTime}`);
  }

  addCalendarDays(date: string, days: number): string {
    const [year, month, day] = this.dateParts(date);
    const shifted = new Date(Date.UTC(year, month - 1, day + days));
    return [
      shifted.getUTCFullYear().toString().padStart(4, '0'),
      String(shifted.getUTCMonth() + 1).padStart(2, '0'),
      String(shifted.getUTCDate()).padStart(2, '0')
    ].join('-');
  }

  addCalendarMonths(date: string, months: number): string {
    const [year, month, day] = this.dateParts(date);
    const shifted = new Date(Date.UTC(year, month - 1 + months, 1));
    const targetYear = shifted.getUTCFullYear();
    const targetMonth = shifted.getUTCMonth() + 1;
    return [
      targetYear.toString().padStart(4, '0'),
      String(targetMonth).padStart(2, '0'),
      String(Math.min(day, this.daysInMonth(targetYear, targetMonth))).padStart(2, '0')
    ].join('-');
  }

  daysInMonth(year: number, month: number): number {
    return new Date(Date.UTC(year, month, 0)).getUTCDate();
  }

  dayOfWeek(date: string): number {
    const [year, month, day] = this.dateParts(date);
    return new Date(Date.UTC(year, month - 1, day)).getUTCDay();
  }

  private parseDateTime(value: string): Date | null {
    if (!HAS_TIME_ZONE_SUFFIX.test(value)) {
      const match = /^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2})(?::(\d{2}))?$/.exec(value);
      if (!match) {
        return null;
      }

      const [, year, month, day, hour, minute, second = '0'] = match;
      const date = new Date(Date.UTC(
        Number(year),
        Number(month) - 1,
        Number(day),
        Number(hour),
        Number(minute),
        Number(second)
      ));
      return Number.isNaN(date.getTime()) ? null : date;
    }

    const date = new Date(value);
    return Number.isNaN(date.getTime()) ? null : date;
  }

  private dateParts(date: string): [number, number, number] {
    const [year, month, day] = date.split('-').map(Number);
    return [year, month, day];
  }

  private dateKeyFromParts(parts: Intl.DateTimeFormatPart[]): string {
    const value = (type: string): string =>
      parts.find(part => part.type === type)?.value ?? '';
    return `${value('year')}-${value('month')}-${value('day')}`;
  }
}
