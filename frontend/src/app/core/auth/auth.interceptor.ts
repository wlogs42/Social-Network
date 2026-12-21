import { HttpErrorResponse, HttpInterceptorFn, HttpRequest } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, from, switchMap, throwError } from 'rxjs';
import { API_BASE_URL } from '../api/api-base-url';
import { AuthStore } from './auth-store';

const PUBLIC_AUTH_ENDPOINTS = [
  'login',
  'register',
  'refresh',
  'logout',
  'confirm-email',
  'resend-confirmation',
  'forgot-password',
  'reset-password',
].map((path) => `/auth/${path}`);

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const auth = inject(AuthStore);
  const apiUrl = inject(API_BASE_URL);

  if (!request.url.startsWith(apiUrl)) {
    return next(request);
  }

  const isPublic = PUBLIC_AUTH_ENDPOINTS.some((path) => request.url === `${apiUrl}${path}`);
  const withToken = (req: HttpRequest<unknown>) => {
    const token = auth.token;
    return token && !isPublic
      ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
      : req;
  };

  return next(withToken(request)).pipe(
    catchError((error: unknown) => {
      if (!(error instanceof HttpErrorResponse) || error.status !== 401 || isPublic) {
        return throwError(() => error);
      }

      return from(auth.refresh()).pipe(
        switchMap((refreshed) => {
          if (!refreshed) {
            void auth.signOut('expired');
            return throwError(() => error);
          }
          return next(withToken(request));
        }),
      );
    }),
  );
};
