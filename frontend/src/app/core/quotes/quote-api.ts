import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import { QuoteSnapshot } from '../../shared/models/quote';

/** A snapshot and how old it already was when the server sent it. */
export interface AgedSnapshot {
  snapshot: QuoteSnapshot;
  ageMs: number;
}

@Injectable({ providedIn: 'root' })
export class QuoteApi {
  private readonly http = inject(HttpClient);

  getLatest(): Observable<AgedSnapshot> {
    return this.http.get<QuoteSnapshot>('/api/quotes', { observe: 'response' }).pipe(
      map((response) => {
        const snapshot = response.body!;
        return { snapshot, ageMs: ageAt(response.headers.get('Date'), snapshot.fetchedAt) };
      }),
    );
  }
}

// Both instants come from the server, so the clock of the browser does not matter.
function ageAt(serverDate: string | null, fetchedAt: string): number {
  return serverDate ? Math.max(0, Date.parse(serverDate) - Date.parse(fetchedAt)) : 0;
}
