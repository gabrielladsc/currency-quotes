import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';

const URL = '/api/me/favorites';

@Injectable({ providedIn: 'root' })
export class FavoritesApi {
  private readonly http = inject(HttpClient);

  get(): Observable<string[]> {
    return this.http.get<string[]>(URL);
  }

  add(currencyCode: string): Observable<void> {
    return this.http.put<void>(`${URL}/${currencyCode}`, null);
  }

  remove(currencyCode: string): Observable<void> {
    return this.http.delete<void>(`${URL}/${currencyCode}`);
  }
}
