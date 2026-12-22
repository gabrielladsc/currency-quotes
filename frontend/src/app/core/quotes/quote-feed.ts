import { inject, Injectable, signal } from '@angular/core';
import { QuoteSnapshot } from '../../shared/models/quote';
import { QuoteApi } from './quote-api';
import { QuoteStore } from './quote-store';

export const UNAVAILABLE_RETRY_MS = 5_000;

/** Keeps the store supplied with quotes. */
@Injectable({ providedIn: 'root' })
export class QuoteFeed {
  private readonly api = inject(QuoteApi);
  private readonly store = inject(QuoteStore);
  private readonly unavailable = signal(false);
  private retryTimer?: ReturnType<typeof setTimeout>;
  private isStarted = false;

  /** True while there is nothing to show because no request has succeeded yet. */
  readonly isUnavailable = this.unavailable.asReadonly();

  start(): void {
    if (this.isStarted) {
      return;
    }

    this.isStarted = true;
    this.load();
  }

  private load(): void {
    this.api.getLatest().subscribe({
      next: (snapshot) => this.receive(snapshot),
      // With quotes on screen a failure changes nothing: they age and are then marked as stale.
      error: () => this.retryWhileEmpty(),
    });
  }

  private receive(snapshot: QuoteSnapshot): void {
    this.store.apply(snapshot);
    this.unavailable.set(false);
  }

  private retryWhileEmpty(): void {
    if (this.store.snapshot()) {
      return;
    }

    this.unavailable.set(true);
    this.retryTimer ??= setTimeout(() => {
      this.retryTimer = undefined;
      this.load();
    }, UNAVAILABLE_RETRY_MS);
  }
}
