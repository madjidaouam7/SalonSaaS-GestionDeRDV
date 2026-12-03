import {
  HttpContextToken,
  HttpErrorResponse,
  HttpInterceptorFn
} from '@angular/common/http';

import { inject } from '@angular/core';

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

  const isExcludedEndpoint = excludedEndpoints.some(endpoint =>
    req.url.includes(endpoint)
  );

  const accessToken = authService.getAccessToken();

  const authReq =
    accessToken && !isExcludedEndpoint
      ? req.clone({
        setHeaders: {
          Authorization: `Bearer ${accessToken}`
        }
      })
      : req;

  const retryWithToken = (token: string) => {
    const retryReq = req.clone({
      context: req.context.set(REFRESH_RETRIED, true),
      setHeaders: {
        Authorization: `Bearer ${token}`
      }
    });

    return next(retryReq).pipe(
      catchError(retryError => {
        if (retryError instanceof HttpErrorResponse &&
          retryError.status === 401) {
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

      if (req.context.get(REFRESH_RETRIED)) {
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
