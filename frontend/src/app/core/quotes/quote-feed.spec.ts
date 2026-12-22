import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { QUOTES_HUB } from '../realtime/quotes-hub';
import { POLLING_AFTER_MS, QuoteFeed, UNAVAILABLE_RETRY_MS } from './quote-feed';
import { QuoteStore } from './quote-store';

class FakeHub {
  starts = 0;
  failuresLeft = 0;
  push: (snapshot: unknown) => void = () => undefined;
  drop: () => void = () => undefined;
  restore: () => void = () => undefined;

  start = async () => {
    this.starts++;
    if (this.failuresLeft > 0) {
      this.failuresLeft--;
      throw new Error('unreachable');
    }
  };
  on = (_event: string, handler: (snapshot: unknown) => void) => (this.push = handler);
  onreconnecting = (handler: () => void) => (this.drop = handler);
  onreconnected = (handler: () => void) => (this.restore = handler);
  onclose = () => undefined;
}

describe('QuoteFeed', () => {
  const snapshot = (minute: number) => ({
    fetchedAt: `2026-12-22T16:${minute}:00Z`,
    isStale: false,
    quotes: [],
  });

  let hub: FakeHub;
  let feed: QuoteFeed;
  let http: HttpTestingController;

  beforeEach(() => {
    vi.useFakeTimers();
    hub = new FakeHub();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: QUOTES_HUB, useValue: hub },
      ],
    });
    feed = TestBed.inject(QuoteFeed);
    http = TestBed.inject(HttpTestingController);
  });
  afterEach(() => vi.useRealTimers());

  const answerRequests = () =>
    http.match('/api/quotes').map((request) => request.flush(snapshot(10))).length;

  const startConnected = async () => {
    feed.start();
    await vi.advanceTimersByTimeAsync(0);
    answerRequests();
  };

  it('retries until the first snapshot arrives', () => {
    feed.start();
    http.expectOne('/api/quotes').flush(null, { status: 503, statusText: 'Unavailable' });
    expect(feed.isUnavailable()).toBe(true);
    vi.advanceTimersByTime(UNAVAILABLE_RETRY_MS);
    http.expectOne('/api/quotes').flush(snapshot(10));

    expect(feed.isUnavailable()).toBe(false);
  });

  it('applies the snapshots pushed by the server', async () => {
    await startConnected();

    hub.push(snapshot(11));

    expect(feed.status()).toBe('live');
    expect(TestBed.inject(QuoteStore).snapshot()?.fetchedAt).toBe('2026-12-22T16:11:00Z');
  });

  it('polls when the connection stays down, and loads again once it returns', async () => {
    await startConnected();

    hub.drop();
    expect(feed.status()).toBe('reconnecting');
    vi.advanceTimersByTime(POLLING_AFTER_MS);
    expect(feed.status()).toBe('polling');
    expect(answerRequests()).toBe(1);
    hub.restore();

    expect(feed.status()).toBe('live');
    expect(answerRequests()).toBe(1);
  });

  it('keeps trying when the first connection fails', async () => {
    hub.failuresLeft = 1;

    feed.start();
    await vi.advanceTimersByTimeAsync(1_000);

    expect(hub.starts).toBe(2);
    expect(feed.status()).toBe('live');
  });
});
