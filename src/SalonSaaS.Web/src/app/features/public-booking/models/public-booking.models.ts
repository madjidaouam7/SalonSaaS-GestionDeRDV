import type { EmployeeResponse } from '../../employees/models/employee.models';
import type {
  CreateAppointmentRequest,
  CreateAppointmentResponse
} from '../../appointments/models/appointment.models';
import type { MySalonResponse } from '../../salons/models/salon.models';
import type { ServiceCategoryResponse } from '../../service-categories/models/service-category.models';
import type { ServiceResponse } from '../../services/models/service.models';

export type PublicSalonResponse = Pick<
  MySalonResponse,
  'id' | 'name' | 'slug' | 'phoneNumber' | 'email' | 'address' | 'description'
>;

export type PublicServiceCategoryResponse = Pick<
  ServiceCategoryResponse,
  'id' | 'name' | 'displayOrder'
>;

export type PublicServiceResponse = Pick<
  ServiceResponse,
  'id' | 'serviceCategoryId' | 'name' | 'description' | 'price' | 'durationMinutes'
>;

export type PublicEmployeeResponse = Pick<
  EmployeeResponse,
  'id' | 'firstName' | 'lastName' | 'photoUrl' | 'description'
>;

export interface PublicEmployeesByServiceResponse {
  employees: PublicEmployeeResponse[];
}

export interface AvailableAppointmentSlotResponse {
  startAt: string;
  endAt: string;
  isAvailable: boolean;
}

export type CreatePublicAppointmentRequest = Omit<
  CreateAppointmentRequest,
  'isPublic'
> & {
  isPublic: true;
};

export type CreatePublicAppointmentResponse = CreateAppointmentResponse;
