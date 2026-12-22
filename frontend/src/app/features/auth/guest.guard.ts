import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { SessionStore } from '../../core/auth/session-store';

/** Sign-in and registration make no sense for someone already signed in. */
export const guestGuard: CanActivateFn = () =>
  inject(SessionStore).user() ? inject(Router).parseUrl('/') : true;
