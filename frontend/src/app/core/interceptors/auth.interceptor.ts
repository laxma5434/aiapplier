import { HttpInterceptorFn, HttpErrorResponse, HttpRequest, HttpHandlerFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, switchMap, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

let isRefreshing = false;

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);

  // Skip auth header for auth endpoints (except logout)
  if (isAuthRequest(req) && !req.url.includes('/auth/logout')) {
    return next(req);
  }

  const token = authService.getAccessToken();
  const authReq = token ? addAuthHeader(req, token) : req;

  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401 && !isAuthRequest(req)) {
        return handleUnauthorized(req, next, authService);
      }
      return throwError(() => error);
    }),
  );
};

function addAuthHeader(req: HttpRequest<unknown>, token: string): HttpRequest<unknown> {
  return req.clone({
    setHeaders: {
      Authorization: `Bearer ${token}`,
    },
  });
}

function handleUnauthorized(
  req: HttpRequest<unknown>,
  next: HttpHandlerFn,
  authService: AuthService,
) {
  if (isRefreshing) {
    authService.logout();
    return throwError(() => new Error('Session expired'));
  }

  isRefreshing = true;

  return authService.refreshToken().pipe(
    switchMap((response) => {
      isRefreshing = false;
      return next(addAuthHeader(req, response.accessToken));
    }),
    catchError((error) => {
      isRefreshing = false;
      authService.logout();
      return throwError(() => error);
    }),
  );
}

function isAuthRequest(req: HttpRequest<unknown>): boolean {
  return req.url.includes('/auth/login') ||
    req.url.includes('/auth/register') ||
    req.url.includes('/auth/refresh') ||
    req.url.includes('/auth/forgot-password') ||
    req.url.includes('/auth/reset-password');
}
