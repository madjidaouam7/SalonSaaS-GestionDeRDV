import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, of, tap } from 'rxjs';

import {
  RegisterOwnerRequest,
  RegisterOwnerResponse,
  LoginRequest,
  LoginResponse,
  RefreshTokenRequest,
  RefreshTokenResponse,
  LogoutRequest,
  CurrentUserResponse
} from '../models/auth.models';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly http = inject(HttpClient);

  private readonly apiUrl = '/api/auth';

  private readonly accessTokenKey = 'accessToken';
  private readonly refreshTokenKey = 'refreshToken';

  readonly isAuthenticated = signal<boolean>(
    !!sessionStorage.getItem(this.accessTokenKey)
  );

  register(request: RegisterOwnerRequest): Observable<RegisterOwnerResponse> {
    return this.http
      .post<RegisterOwnerResponse>(`${this.apiUrl}/register`, request)
      .pipe(
        tap(response =>
          this.saveTokens(response.accessToken, response.refreshToken)
        )
      );
  }

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${this.apiUrl}/login`, request)
      .pipe(
        tap(response =>
          this.saveTokens(response.accessToken, response.refreshToken)
        )
      );
  }

  refreshToken(): Observable<RefreshTokenResponse> {
    const refreshToken = this.getRefreshToken();

    if (!refreshToken) {
      throw new Error('Refresh token introuvable.');
    }

    const request: RefreshTokenRequest = { refreshToken };

    return this.http
      .post<RefreshTokenResponse>(`${this.apiUrl}/refresh`, request)
      .pipe(
        tap(response =>
          this.saveTokens(response.accessToken, response.refreshToken)
        )
      );
  }

  logout(): Observable<void> {
    const refreshToken = this.getRefreshToken();

    if (!refreshToken) {
      this.clearSession();
      return of(void 0);
    }

    const request: LogoutRequest = { refreshToken };

    return this.http
      .post<void>(`${this.apiUrl}/logout`, request)
      .pipe(
        tap(() => this.clearSession())
      );
  }

  getCurrentUser(): Observable<CurrentUserResponse> {
    return this.http.get<CurrentUserResponse>(`${this.apiUrl}/me`);
  }

  getAccessToken(): string | null {
    return sessionStorage.getItem(this.accessTokenKey);
  }

  getRefreshToken(): string | null {
    return sessionStorage.getItem(this.refreshTokenKey);
  }

  clearSession(): void {
    sessionStorage.removeItem(this.accessTokenKey);
    sessionStorage.removeItem(this.refreshTokenKey);

    this.isAuthenticated.set(false);
  }

  private saveTokens(accessToken: string, refreshToken: string): void {
    sessionStorage.setItem(this.accessTokenKey, accessToken);
    sessionStorage.setItem(this.refreshTokenKey, refreshToken);

    this.isAuthenticated.set(true);
  }
}
