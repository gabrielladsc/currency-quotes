import { TestBed } from '@angular/core/testing';
import { QuoteStore, STALE_AFTER_MS } from './quote-store';

describe('QuoteStore', () => {
  const snapshotAt = (fetchedAt: string, isStale = false) => ({ fetchedAt, isStale, quotes: [] });

  beforeEach(() => vi.useFakeTimers());
  afterEach(() => vi.useRealTimers());

  it('ignores a snapshot that is not newer than the current one', () => {
    const store = TestBed.inject(QuoteStore);

    store.apply(snapshotAt('2026-12-22T16:10:00Z'));
    store.apply(snapshotAt('2026-12-22T16:09:00Z'));

    expect(store.snapshot()?.fetchedAt).toBe('2026-12-22T16:10:00Z');
  });

  it('turns stale after three minutes without a newer snapshot', () => {
    const store = TestBed.inject(QuoteStore);
    store.apply(snapshotAt('2026-12-22T16:10:00Z'));

    vi.advanceTimersByTime(STALE_AFTER_MS);
    expect(store.isStale()).toBe(false);
    vi.advanceTimersByTime(30_000);

    expect(store.isStale()).toBe(true);
  });

  it('counts the age a snapshot already had when it arrived', () => {
    const store = TestBed.inject(QuoteStore);

    store.apply(snapshotAt('2026-12-22T16:10:00Z'), STALE_AFTER_MS + 1);

    expect(store.isStale()).toBe(true);
  });

  it('turns stale when the server says so about the same snapshot', () => {
    const store = TestBed.inject(QuoteStore);
    store.apply(snapshotAt('2026-12-22T16:10:00Z'));

    store.apply(snapshotAt('2026-12-22T16:10:00Z', true));

    expect(store.isStale()).toBe(true);
  });

  it('is stale when the server says so', () => {
    const store = TestBed.inject(QuoteStore);

    store.apply(snapshotAt('2026-12-22T16:10:00Z', true));

    expect(store.isStale()).toBe(true);
  });
});
