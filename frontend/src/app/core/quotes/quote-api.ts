import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { QuoteSnapshot } from '../../shared/models/quote';

@Injectable({ providedIn: 'root' })
export class QuoteApi {
  private readonly http = inject(HttpClient);

  getLatest(): Observable<QuoteSnapshot> {
    return this.http.get<QuoteSnapshot>('/api/quotes');
  }
}
