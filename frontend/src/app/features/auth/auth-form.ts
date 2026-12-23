import { HttpErrorResponse } from '@angular/common/http';
import { inject, signal } from '@angular/core';
import { FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Observable } from 'rxjs';
import { SessionStore } from '../../core/auth/session-store';
import { Session } from '../../shared/models/session';
import { authErrorMessage } from './auth-error-message';

/** The same limits the API enforces. */
export const PASSWORD_VALIDATORS = [
  Validators.required,
  Validators.minLength(8),
  Validators.maxLength(128),
];

/** What sign-in and registration do alike. Call it while constructing a component. */
export function createAuthSubmission() {
  const sessions = inject(SessionStore);
  const router = inject(Router);
  const errorMessage = signal('');
  const isPending = signal(false);

  return {
    errorMessage: errorMessage.asReadonly(),
    isPending: isPending.asReadonly(),
    submit(form: FormGroup, send: () => Observable<Session>): void {
      form.markAllAsTouched();
      if (form.invalid || isPending()) {
        return;
      }

      isPending.set(true);
      errorMessage.set('');
      send().subscribe({
        next: (session) => {
          sessions.start(session);
          void router.navigateByUrl('/');
        },
        error: (error: HttpErrorResponse) => {
          isPending.set(false);
          errorMessage.set(authErrorMessage(error));
        },
      });
    },
  };
}
