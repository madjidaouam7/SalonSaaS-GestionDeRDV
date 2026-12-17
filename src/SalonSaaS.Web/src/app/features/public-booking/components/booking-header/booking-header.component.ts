import { Component, OnInit, inject, signal } from '@angular/core';

import { BookingSessionService } from '../../services/booking-session.service';
import { PublicBookingService } from '../../services/public-booking.service';

@Component({
  selector: 'app-booking-header',
  standalone: true,
  templateUrl: './booking-header.component.html',
  styleUrl: './booking-header.component.scss'
})
export class BookingHeaderComponent implements OnInit {
  private readonly bookingSession = inject(BookingSessionService);
  private readonly publicBookingService = inject(PublicBookingService);

  readonly salonName = signal<string | null>(null);
  readonly salonNameLoadFailed = signal(false);

  ngOnInit(): void {
    const salonSlug = this.bookingSession.salonSlug;
    if (!salonSlug) {
      this.salonNameLoadFailed.set(true);
      return;
    }

    this.publicBookingService.getSalonBySlug(salonSlug).subscribe({
      next: salon => this.salonName.set(salon.name),
      error: () => this.salonNameLoadFailed.set(true)
    });
  }
}
