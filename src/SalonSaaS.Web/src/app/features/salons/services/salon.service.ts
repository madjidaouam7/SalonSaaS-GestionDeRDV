import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import {
  MySalonResponse,
  ChangeSalonSlugRequest,
  SetupAssistantProgressAction,
  SetupAssistantStep,
  UpdateSetupAssistantProgressRequest,
  UpdateSalonRequest
} from '../models/salon.models';

@Injectable({
  providedIn: 'root'
})
export class SalonService {
  private readonly http = inject(HttpClient);

  private readonly apiUrl = '/api/salons';

  getMySalon(): Observable<MySalonResponse> {
    return this.http.get<MySalonResponse>(`${this.apiUrl}/me`);
  }

  updateSalon(request: UpdateSalonRequest): Observable<void> {
    return this.http.put<void>(`${this.apiUrl}/me`, request);
  }

  changePublication(isPublished: boolean): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/me/publication`, {
      isPublished
    });
  }

  changeSalonSlug(request: ChangeSalonSlugRequest): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/me/slug`, request);
  }

  updateSetupAssistantProgress(
    action: SetupAssistantProgressAction,
    step?: SetupAssistantStep
  ): Observable<void> {
    const request: UpdateSetupAssistantProgressRequest = {
      action,
      step: step ?? null
    };

    return this.http.patch<void>(
      `${this.apiUrl}/me/setup-assistant/progress`,
      request
    );
  }
}
