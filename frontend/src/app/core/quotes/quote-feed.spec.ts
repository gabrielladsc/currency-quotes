import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { QuoteFeed, UNAVAILABLE_RETRY_MS } from './quote-feed';
import { QuoteStore } from './quote-store';

describe('QuoteFeed', () => {
  beforeEach(() => {
    vi.useFakeTimers();
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
  });
  afterEach(() => vi.useRealTimers());

  it('retries until the first snapshot arrives', () => {
    const feed = TestBed.inject(QuoteFeed);
    const http = TestBed.inject(HttpTestingController);

    feed.start();
    http.expectOne('/api/quotes').flush(null, { status: 503, statusText: 'Unavailable' });
    expect(feed.isUnavailable()).toBe(true);
    vi.advanceTimersByTime(UNAVAILABLE_RETRY_MS);
    http
      .expectOne('/api/quotes')
      .flush({ fetchedAt: '2026-12-22T16:10:00Z', isStale: false, quotes: [] });

    expect(feed.isUnavailable()).toBe(false);
    expect(TestBed.inject(QuoteStore).snapshot()).not.toBeNull();
  });
});
