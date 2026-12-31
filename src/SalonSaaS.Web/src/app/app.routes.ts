
import { Routes } from '@angular/router';

import { LoginComponent } from './features/auth/pages/login/login.component';
import { RegisterComponent } from './features/auth/pages/register/register.component';

import { DashboardComponent } from './features/dashboard/dashboard.component';
import { OverviewComponent } from './features/dashboard/pages/overview/overview.component';

import { SalonInformationComponent } from './features/salons/components/salon-information/salon-information.component';
import { SetupAssistantPageComponent } from './features/setup-assistant/pages/setup-assistant-page/setup-assistant-page.component';

import { ServiceCategoriesComponent } from './features/service-categories/pages/service-categories/service-categories.component';
import { ServicesComponent } from './features/services/pages/services/services.component';
import { EmployeesComponent } from './features/employees/pages/employees/employees.component';
import { EmployeeWorkingHoursComponent } from './features/employees/pages/employee-working-hours/employee-working-hours.component';
import { SalonWorkingHoursComponent } from './features/salon-working-hours/pages/salon-working-hours/salon-working-hours.component';
import { ClosuresComponent } from './features/closures/pages/closures/closures.component';
import { AppointmentsComponent } from './features/appointments/pages/appointments.component';
import { PublicSalonHomeComponent } from './features/public-booking/pages/public-salon-home/public-salon-home.component';
import { ServiceSelectionComponent } from './features/public-booking/pages/service-selection/service-selection.component';
import { EmployeeSelectionComponent } from './features/public-booking/pages/employee-selection/employee-selection.component';
import { DateTimeSelectionComponent } from './features/public-booking/pages/date-time-selection/date-time-selection.component';
import { CustomerConfirmationComponent } from './features/public-booking/pages/customer-confirmation/customer-confirmation.component';

import { authGuard } from './core/guards/auth.guard';
import { guestGuard } from './core/guards/guest.guard';
import { publicSalonGuard } from './core/guards/public-salon.guard';
import { setupAssistantGuard } from './core/guards/setup-assistant.guard';
import { PrivacyPolicy } from './features/legal/pages/privacy-policy/privacy-policy';
import { StatisticsComponent } from './features/statistics/statistics.component';

export const routes: Routes = [

  {
    path: 'privacy-policy',
    component: PrivacyPolicy
  },
  {
    path: 'salon/:slug',
    component: PublicSalonHomeComponent,
    canActivate: [publicSalonGuard]
  },
  {
    path: 'salon/:slug/booking/services',
    component: ServiceSelectionComponent,
    canActivate: [publicSalonGuard]
  },
  {
    path: 'salon/:slug/booking/barber',
    component: EmployeeSelectionComponent,
    canActivate: [publicSalonGuard]
  },
  {
    path: 'salon/:slug/booking/date-time',
    component: DateTimeSelectionComponent,
    canActivate: [publicSalonGuard]
  },
  {
    path: 'salon/:slug/booking/customer',
    component: CustomerConfirmationComponent,
    canActivate: [publicSalonGuard]
  },
  {
    path: 'login',
    component: LoginComponent,
    canActivate: [guestGuard]
  },
  {
    path: 'register',
    component: RegisterComponent,
    canActivate: [guestGuard]
  },
  {
    path: 'setup',
    component: SetupAssistantPageComponent,
    canActivate: [authGuard, setupAssistantGuard]
  },
  {
    path: 'dashboard',
    component: DashboardComponent,
    canActivate: [authGuard],
    children: [
      {
        path: '',
        component: OverviewComponent
      },
      {
        path: 'salon',
        component: SalonInformationComponent
      },
      {
        path: 'categories',
        component: ServiceCategoriesComponent
      },
      {
        path: 'services',
        component: ServicesComponent
      },
      {
        path: 'employees',
        component: EmployeesComponent
      },
      {
        path: 'salon-hours',
        component: SalonWorkingHoursComponent
      },
      {
        path: 'employees/working-hours',
        component: EmployeeWorkingHoursComponent
      },
      {
        path: 'closures',
        component: ClosuresComponent
      },
      {
        path: 'appointments',
        component: AppointmentsComponent
      },
      {
        path: 'statistics',
        component: StatisticsComponent
      }
    ]
  },
  {
    path: '**',
    redirectTo: 'login'
  }
];
