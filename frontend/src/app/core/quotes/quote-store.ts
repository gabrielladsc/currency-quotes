import { computed, DestroyRef, inject, Injectable, signal } from '@angular/core';
import { QuoteSnapshot } from '../../shared/models/quote';

export const STALE_AFTER_MS = 3 * 60_000;
const CLOCK_INTERVAL_MS = 15_000;

/** The single source of the latest quotes, whatever delivered them. */
@Injectable({ providedIn: 'root' })
export class QuoteStore {
  private readonly latest = signal<QuoteSnapshot | null>(null);
  private readonly receivedAt = signal(0);
  private readonly now = signal(Date.now());

  readonly snapshot = this.latest.asReadonly();

  readonly isStale = computed(() => {
    const snapshot = this.latest();
    return (
      snapshot !== null && (snapshot.isStale || this.now() - this.receivedAt() > STALE_AFTER_MS)
    );
  });

  constructor() {
    const clock = setInterval(() => this.now.set(Date.now()), CLOCK_INTERVAL_MS);
    inject(DestroyRef).onDestroy(() => clearInterval(clock));
  }

  /** Keeps whichever snapshot has the latest `fetchedAt`, since answers may arrive out of order. */
  apply(snapshot: QuoteSnapshot, ageMs = 0): void {
    const latest = this.latest();
    if (latest && Date.parse(snapshot.fetchedAt) <= Date.parse(latest.fetchedAt)) {
      // The same snapshot again, now reported as stale by the server.
      if (snapshot.fetchedAt === latest.fetchedAt && snapshot.isStale) {
        this.latest.set(snapshot);
      }

      return;
    }

    this.latest.set(snapshot);
    this.receivedAt.set(Date.now() - ageMs);
    this.now.set(Date.now());
  }
}
