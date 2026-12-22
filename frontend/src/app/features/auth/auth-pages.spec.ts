import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { Type } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { SessionStore } from '../../core/auth/session-store';
import { LoginPage } from './login-page';
import { RegisterPage } from './register-page';

describe('authentication pages', () => {
  let fixture: ComponentFixture<unknown>;
  let http: HttpTestingController;

  const open = async (page: Type<unknown>) => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(page);
    await fixture.whenStable();
  };

  const submit = async (fields: Record<string, string>) => {
    for (const [name, content] of Object.entries(fields)) {
      const input: HTMLInputElement = fixture.nativeElement.querySelector(
        `[formcontrolname="${name}"]`,
      );
      input.value = content;
      input.dispatchEvent(new Event('input'));
    }
    fixture.nativeElement.querySelector('button').click();
    await fixture.whenStable();
  };

  const session = {
    accessToken: 'token',
    expiresAt: new Date(Date.now() + 60_000).toISOString(),
    user: { name: 'Ana', email: 'ana@example.com' },
  };

  it('does not send an incomplete form', async () => {
    await open(LoginPage);

    await submit({ email: 'not-an-email', password: 'short' });

    http.expectNone('/api/auth/login');
    expect(fixture.nativeElement.textContent).toContain('Informe um e-mail válido.');
  });

  it('starts the session after signing in', async () => {
    await open(LoginPage);

    await submit({ email: 'ana@example.com', password: 'secret-password' });
    http.expectOne('/api/auth/login').flush(session);

    expect(TestBed.inject(SessionStore).user()?.name).toBe('Ana');
  });

  it('explains in Portuguese that the email is taken', async () => {
    await open(RegisterPage);

    await submit({ name: 'Ana', email: 'ana@example.com', password: 'secret-password' });
    http
      .expectOne('/api/auth/register')
      .flush({ code: 'email_already_registered' }, { status: 409, statusText: 'Conflict' });
    await fixture.whenStable();

    expect(fixture.nativeElement.textContent).toContain('Este e-mail já está cadastrado.');
  });
});
