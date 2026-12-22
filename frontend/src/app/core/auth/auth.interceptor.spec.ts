import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, Router } from '@angular/router';
import { authInterceptor } from './auth.interceptor';
import { SessionStore } from './session-store';

describe('authInterceptor', () => {
  let client: HttpClient;
  let http: HttpTestingController;
  let sessions: SessionStore;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    client = TestBed.inject(HttpClient);
    http = TestBed.inject(HttpTestingController);
    sessions = TestBed.inject(SessionStore);
    sessions.start({
      accessToken: 'token',
      expiresAt: new Date(Date.now() + 60_000).toISOString(),
      user: { name: 'Ana', email: 'ana@example.com' },
    });
  });

  it('sends the token only to the endpoints of the user', () => {
    client.get('/api/me/favorites').subscribe();
    client.get('/api/quotes').subscribe();

    const favorites = http.expectOne('/api/me/favorites').request;
    expect(favorites.headers.get('Authorization')).toBe('Bearer token');
    expect(http.expectOne('/api/quotes').request.headers.has('Authorization')).toBe(false);
  });

  it('ends the session and leads to sign-in when the token is refused', () => {
    const navigate = vi.spyOn(TestBed.inject(Router), 'navigateByUrl');
    client.get('/api/me/favorites').subscribe({ error: () => undefined });

    http.expectOne('/api/me/favorites').flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(sessions.hasExpired()).toBe(true);
    expect(navigate).toHaveBeenCalledWith('/entrar');
  });
});
