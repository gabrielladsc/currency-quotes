import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { SessionStore } from './session-store';

/** Only the endpoints of the signed-in user receive the token. */
const PROTECTED_PREFIX = '/api/me/';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  if (!request.url.startsWith(PROTECTED_PREFIX)) {
    return next(request);
  }

  const sessions = inject(SessionStore);
  const router = inject(Router);
  const goToSignIn = () => void router.navigateByUrl('/entrar');
  const token = sessions.accessToken();
  if (!token) {
    if (sessions.hasExpired()) {
      goToSignIn();
    }

    return next(request);
  }

  return next(request.clone({ setHeaders: { Authorization: `Bearer ${token}` } })).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        sessions.expire();
        goToSignIn();
      }

      return throwError(() => error);
    }),
  );
};
