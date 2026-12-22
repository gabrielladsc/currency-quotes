import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { HistoryPeriod, QuoteHistory } from '../../shared/models/history';

@Injectable({ providedIn: 'root' })
export class HistoryApi {
  private readonly http = inject(HttpClient);

  get(currencyCode: string, period: HistoryPeriod): Observable<QuoteHistory> {
    return this.http.get<QuoteHistory>(`/api/quotes/${encodeURIComponent(currencyCode)}/history`, {
      params: { period },
    });
  }
}
