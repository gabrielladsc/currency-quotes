import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { firstValueFrom } from 'rxjs';
import { QuoteApi } from './quote-api';

describe('QuoteApi', () => {
  it('reads the latest snapshot', async () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    const snapshot = { fetchedAt: '2026-12-22T16:10:00Z', isStale: false, quotes: [] };

    const answer = firstValueFrom(TestBed.inject(QuoteApi).getLatest());
    TestBed.inject(HttpTestingController).expectOne('/api/quotes').flush(snapshot);

    expect(await answer).toEqual(snapshot);
  });
});
