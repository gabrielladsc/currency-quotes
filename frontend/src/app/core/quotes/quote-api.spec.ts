import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { QuoteApi } from './quote-api';

describe('QuoteApi', () => {
  it('reads the latest snapshot and how old the server says it is', async () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    const snapshot = { fetchedAt: '2026-12-22T16:10:00Z', isStale: false, quotes: [] };

    const answer = firstValueFrom(TestBed.inject(QuoteApi).getLatest());
    TestBed.inject(HttpTestingController)
      .expectOne('/api/quotes')
      .flush(snapshot, { headers: { Date: 'Tue, 22 Dec 2026 16:12:00 GMT' } });

    expect(await answer).toEqual({ snapshot, ageMs: 120_000 });
  });
});
