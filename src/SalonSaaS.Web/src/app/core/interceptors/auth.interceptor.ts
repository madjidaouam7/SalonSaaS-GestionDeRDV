import {
  HttpContextToken,
  HttpErrorResponse,
  HttpInterceptorFn
} from '@angular/common/http';

import { inject, isDevMode } from '@angular/core';

import {
  BehaviorSubject,
  catchError,
  filter,
  finalize,
  switchMap,
  take,
  throwError
} from 'rxjs';

import { AuthService } from '../../features/auth/services/auth.service';

const API_BASE_URL = 'https://salonsaas-api.onrender.com';

const REFRESH_RETRIED = new HttpContextToken<boolean>(() => false);

let isRefreshing = false;

const refreshTokenSubject = new BehaviorSubject<string | null>(null);

const excludedEndpoints = [
  '/api/auth/register',
  '/api/auth/login',
  '/api/auth/refresh',
  '/api/auth/logout',
  '/api/public/'
];

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);

  const apiReq =
    !isDevMode() && req.url.startsWith('/api/')
      ? req.clone({ url: `${API_BASE_URL}${req.url}` })
      : req;

  const isExcludedEndpoint = excludedEndpoints.some(endpoint =>
    apiReq.url.includes(endpoint)
  );

  const accessToken = authService.getAccessToken();

  const authReq =
    accessToken && !isExcludedEndpoint
      ? apiReq.clone({
        setHeaders: {
          Authorization: `Bearer ${accessToken}`
        }
      })
      : apiReq;

  const retryWithToken = (token: string) => {
    const retryReq = apiReq.clone({
      context: apiReq.context.set(REFRESH_RETRIED, true),
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });

    return next(retryReq).pipe(
      catchError(retryError => {
        if (
          retryError instanceof HttpErrorResponse &&
          retryError.status === 401
        ) {
          authService.clearSession();
        }

        return throwError(() => retryError);
      })
    );
  };

  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status !== 401 || isExcludedEndpoint) {
        return throwError(() => error);
      }

      if (apiReq.context.get(REFRESH_RETRIED)) {
        authService.clearSession();
        return throwError(() => error);
      }

      if (!authService.getRefreshToken()) {
        authService.clearSession();
        return throwError(() => error);
      }

      if (isRefreshing) {
        return refreshTokenSubject.pipe(
          filter(token => token !== null),
          take(1),
          switchMap(token => {
            if (!token) {
              return throwError(() => error);
            }

            return retryWithToken(token);
          })
        );
      }

      isRefreshing = true;
      refreshTokenSubject.next(null);

      return authService.refreshToken().pipe(
        catchError(refreshError => {
          refreshTokenSubject.next('');
          authService.clearSession();

          return throwError(() => refreshError);
        }),

        switchMap(response => {
          refreshTokenSubject.next(response.accessToken);
          isRefreshing = false;

          return retryWithToken(response.accessToken);
        }),

        finalize(() => {
          isRefreshing = false;
        })
      );
    })
  );
};
