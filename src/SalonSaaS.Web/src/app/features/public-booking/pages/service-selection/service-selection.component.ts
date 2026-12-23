import { DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { finalize } from 'rxjs/operators';

import { BookingHeaderComponent } from '../../components/booking-header/booking-header.component';
import {
  PublicServiceCategoryResponse,
  PublicServiceResponse
} from '../../models/public-booking.models';
import { BookingSessionService } from '../../services/booking-session.service';
import { PublicBookingService } from '../../services/public-booking.service';

interface ServiceCategorySection extends PublicServiceCategoryResponse {
  services: PublicServiceResponse[];
}

@Component({
  selector: 'app-service-selection',
  standalone: true,
  imports: [BookingHeaderComponent, DecimalPipe, RouterLink],
  templateUrl: './service-selection.component.html',
  styleUrl: './service-selection.component.scss'
})
export class ServiceSelectionComponent implements OnInit {
  private readonly publicBookingService = inject(PublicBookingService);
  private readonly bookingSession = inject(BookingSessionService);
  private readonly router = inject(Router);

  readonly categories = signal<PublicServiceCategoryResponse[]>([]);
  readonly services = signal<PublicServiceResponse[]>([]);
  readonly isLoading = signal(true);
  readonly errorMessage = signal('');
  readonly salonSlug = computed(() => this.bookingSession.salonSlug);
  readonly activeCategoryId = computed(
    () => this.bookingSession.state().activeCategoryId
  );

  readonly selectedServiceIds = computed(
    () => new Set(this.bookingSession.state().selectedServiceIds)
  );
  readonly selectedServices = computed(() => {
    const selectedIds = this.selectedServiceIds();
    return this.services().filter(service => selectedIds.has(service.id));
  });
  readonly categorySections = computed<ServiceCategorySection[]>(() => {
    const servicesByCategory = new Map<string, PublicServiceResponse[]>();
    for (const service of this.services()) {
      const categoryServices = servicesByCategory.get(service.serviceCategoryId) ?? [];
      categoryServices.push(service);
      servicesByCategory.set(service.serviceCategoryId, categoryServices);
    }

    return this.categories().map(category => ({
      ...category,
      services: servicesByCategory.get(category.id) ?? []
    }));
  });
  readonly activeCategory = computed(() => {
    const sections = this.categorySections();
    return sections.find(section => section.id === this.activeCategoryId()) ?? sections[0] ?? null;
  });
  readonly totalPrice = computed(() =>
    this.selectedServices().reduce((total, service) => total + service.price, 0)
  );
  readonly totalDuration = computed(() =>
    this.selectedServices().reduce((total, service) => total + service.durationMinutes, 0)
  );

  ngOnInit(): void {
    this.loadCatalog();
  }

  loadCatalog(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    forkJoin({
      categories: this.publicBookingService.getServiceCategories(),
      services: this.publicBookingService.getServices()
    })
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: ({ categories, services }) => {
          this.categories.set(categories);
          this.services.set(services);
          const currentCategoryId = this.bookingSession.state().activeCategoryId;
          this.bookingSession.setActiveCategoryId(
            categories.some(category => category.id === currentCategoryId)
              ? currentCategoryId
              : categories[0]?.id ?? null
          );

          const activeServiceIds = new Set(services.map(service => service.id));
          const retainedSelections = this.bookingSession.state().selectedServiceIds
            .filter(serviceId => activeServiceIds.has(serviceId));
          this.bookingSession.setSelectedServiceIds(retainedSelections);
        },
        error: error => {
          this.errorMessage.set(this.getErrorMessage(error));
        }
      });
  }

  selectCategory(categoryId: string): void {
    if (this.categories().some(category => category.id === categoryId)) {
      this.bookingSession.setActiveCategoryId(categoryId);
    }
  }

  toggleService(serviceId: string): void {
    const selectedIds = this.bookingSession.state().selectedServiceIds;
    const nextSelection = selectedIds.includes(serviceId)
      ? selectedIds.filter(id => id !== serviceId)
      : [...selectedIds, serviceId];

    this.bookingSession.setSelectedServiceIds(nextSelection);
  }

  continueToBarberSelection(): void {
    const selectedServiceIds = this.selectedServices().map(service => service.id);
    const salonSlug = this.bookingSession.salonSlug;

    if (!salonSlug || selectedServiceIds.length === 0) {
      return;
    }

    this.bookingSession.setSelectedServiceIds(selectedServiceIds);

    void this.router.navigate(['/salon', salonSlug, 'booking', 'barber'], {
      queryParamsHandling: 'preserve'
    });
  }

  private getErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 404) {
        return "Ce salon ou son catalogue n'est pas disponible pour les réservations.";
      }

      if (error.status === 0) {
        return 'Impossible de contacter le serveur. Vérifiez votre connexion puis réessayez.';
      }
    }

    return 'Les prestations ne peuvent pas être chargées pour le moment.';
  }
}
