import { TestBed } from '@angular/core/testing';
import { SessionStore } from './session-store';

describe('SessionStore', () => {
  const session = (minutesLeft: number) => ({
    accessToken: 'token',
    expiresAt: new Date(Date.now() + minutesLeft * 60_000).toISOString(),
    user: { name: 'Ana', email: 'ana@example.com' },
  });

  beforeEach(() => sessionStorage.clear());

  it('restores the session of this tab', () => {
    sessionStorage.setItem('currency-quotes.session', JSON.stringify(session(10)));

    expect(TestBed.inject(SessionStore).user()?.name).toBe('Ana');
  });

  it('starts signed out when what is stored cannot be read', () => {
    sessionStorage.setItem('currency-quotes.session', '{broken');

    expect(TestBed.inject(SessionStore).user()).toBeNull();
    expect(sessionStorage.getItem('currency-quotes.session')).toBeNull();
  });

  it('ends an outdated session and remembers that it expired', () => {
    const store = TestBed.inject(SessionStore);
    store.start(session(-1));

    expect(store.accessToken()).toBeNull();
    expect(store.user()).toBeNull();
    expect(store.hasExpired()).toBe(true);
  });
});
