import { computed, Injectable, signal } from '@angular/core';
import { Session } from '../../shared/models/session';

const STORAGE_KEY = 'currency-quotes.session';

/**
 * Who is signed in. Kept in `sessionStorage`, so it ends with the browser tab.
 * Simple, but readable by injected scripts: production would favor an HttpOnly cookie.
 */
@Injectable({ providedIn: 'root' })
export class SessionStore {
  private readonly session = signal<Session | null>(null);
  private readonly expired = signal(false);

  readonly user = computed(() => this.session()?.user ?? null);
  /** True after a session ran out, until someone signs in again. */
  readonly hasExpired = this.expired.asReadonly();

  constructor() {
    this.session.set(readStoredSession());
    this.accessToken();
  }

  /** The token to send, or null when signed out. An outdated session is ended here. */
  accessToken(): string | null {
    const session = this.session();
    if (session && Date.parse(session.expiresAt) <= Date.now()) {
      this.expire();
      return null;
    }

    return session?.accessToken ?? null;
  }

  start(session: Session): void {
    sessionStorage.setItem(STORAGE_KEY, JSON.stringify(session));
    this.session.set(session);
    this.expired.set(false);
  }

  end(): void {
    sessionStorage.removeItem(STORAGE_KEY);
    this.session.set(null);
    this.expired.set(false);
  }

  expire(): void {
    this.end();
    this.expired.set(true);
  }
}

// Storage can hold something else than what was written, and that must not stop the application.
function readStoredSession(): Session | null {
  try {
    return JSON.parse(sessionStorage.getItem(STORAGE_KEY) ?? 'null') as Session | null;
  } catch {
    sessionStorage.removeItem(STORAGE_KEY);
    return null;
  }
}
