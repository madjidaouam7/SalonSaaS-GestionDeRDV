import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

import { PublicSalonResponse } from '../../models/public-booking.models';
import { BookingSessionService } from '../../services/booking-session.service';
import { PublicBookingService } from '../../services/public-booking.service';

@Component({
  selector: 'app-public-salon-home',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './public-salon-home.component.html',
  styleUrl: './public-salon-home.component.scss'
})
export class PublicSalonHomeComponent implements OnInit {
  private readonly publicBookingService = inject(PublicBookingService);
  private readonly bookingSession = inject(BookingSessionService);
  private readonly router = inject(Router);

  readonly salon = signal<PublicSalonResponse | null>(null);
  readonly isLoading = signal(true);
  readonly errorMessage = signal('');

  ngOnInit(): void {
    this.loadSalon();
  }

  startBooking(): void {
    const salonSlug = this.bookingSession.salonSlug;

    if (!salonSlug) {
      return;
    }

    this.bookingSession.goBackTo('services');

    void this.router.navigate(['/salon', salonSlug, 'booking', 'services'], {
      queryParamsHandling: 'preserve'
    });
  }

  loadSalon(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.publicBookingService.getSalonBySlug().subscribe({
      next: salon => {
        this.salon.set(salon);
        this.isLoading.set(false);
      },
      error: error => {
        this.salon.set(null);
        this.errorMessage.set(this.getErrorMessage(error));
        this.isLoading.set(false);
      }
    });
  }

  private getErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 404) {
        return "Ce salon est introuvable ou n'est pas publié.";
      }

      if (error.status === 0) {
        return 'Impossible de contacter le serveur. Vérifiez votre connexion puis réessayez.';
      }
    }

    return 'Les informations du salon ne sont pas disponibles pour le moment.';
  }
}
