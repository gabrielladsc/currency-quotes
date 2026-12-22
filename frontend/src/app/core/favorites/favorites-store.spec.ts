import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { SessionStore } from '../auth/session-store';
import { Notifier } from '../notifications/notifier';
import { FavoritesStore } from './favorites-store';

describe('FavoritesStore', () => {
  let store: FavoritesStore;
  let http: HttpTestingController;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    store = TestBed.inject(FavoritesStore);
    http = TestBed.inject(HttpTestingController);
  });

  const signIn = () => {
    TestBed.inject(SessionStore).start({
      accessToken: 'token',
      expiresAt: new Date(Date.now() + 60_000).toISOString(),
      user: { name: 'Ana', email: 'ana@example.com' },
    });
    TestBed.tick();
    http.expectOne('/api/me/favorites').flush(['USD']);
  };

  it('loads on sign-in and forgets on sign-out', () => {
    signIn();
    expect([...store.codes()]).toEqual(['USD']);

    TestBed.inject(SessionStore).end();
    TestBed.tick();

    expect(store.codes().size).toBe(0);
  });

  it('says so when the favorites cannot be loaded', () => {
    TestBed.inject(SessionStore).start({
      accessToken: 'token',
      expiresAt: new Date(Date.now() + 60_000).toISOString(),
      user: { name: 'Ana', email: 'ana@example.com' },
    });
    TestBed.tick();

    http.expectOne('/api/me/favorites').flush(null, { status: 500, statusText: 'Server Error' });

    expect(TestBed.inject(Notifier).current()?.text).toBe(
      'Não foi possível carregar as favoritas.',
    );
  });

  it('asks a visitor to sign in without calling the server', () => {
    store.toggle('USD');

    http.expectNone('/api/me/favorites/USD');
    expect(TestBed.inject(Notifier).current()?.text).toBe('Entre para salvar suas favoritas.');
  });

  it('restores the star when saving fails', () => {
    signIn();

    store.toggle('EUR');
    expect(store.codes().has('EUR')).toBe(true);
    http
      .expectOne('/api/me/favorites/EUR')
      .flush(null, { status: 500, statusText: 'Server Error' });

    expect(store.codes().has('EUR')).toBe(false);
    expect(TestBed.inject(Notifier).current()?.text).toBe('Não foi possível salvar a favorita.');
  });
});
