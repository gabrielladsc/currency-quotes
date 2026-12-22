import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Session } from '../../shared/models/session';

@Injectable({ providedIn: 'root' })
export class AuthApi {
  private readonly http = inject(HttpClient);

  register(account: { name: string; email: string; password: string }): Observable<Session> {
    return this.http.post<Session>('/api/auth/register', account);
  }

  signIn(credentials: { email: string; password: string }): Observable<Session> {
    return this.http.post<Session>('/api/auth/login', credentials);
  }
}
