import { inject, Injectable, signal } from '@angular/core';
import { QuoteSnapshot } from '../../shared/models/quote';
import { QUOTES_HUB } from '../realtime/quotes-hub';
import { retryDelayMs } from '../realtime/retry-delay';
import { QuoteApi } from './quote-api';
import { QuoteStore } from './quote-store';

export const UNAVAILABLE_RETRY_MS = 5_000;
export const POLLING_AFTER_MS = 30_000;
export const POLLING_INTERVAL_MS = 60_000;

export type ConnectionStatus = 'connecting' | 'live' | 'reconnecting' | 'polling';

/**
 * Keeps the store supplied with quotes: pushed by the server while connected,
 * and requested periodically when the connection stays down.
 */
@Injectable({ providedIn: 'root' })
export class QuoteFeed {
  private readonly api = inject(QuoteApi);
  private readonly store = inject(QuoteStore);
  private readonly hub = inject(QUOTES_HUB);
  private readonly unavailable = signal(false);
  private readonly connectionStatus = signal<ConnectionStatus>('connecting');
  private retryTimer?: ReturnType<typeof setTimeout>;
  private pollingTimer?: ReturnType<typeof setTimeout>;
  private isStarted = false;

  /** True while there is nothing to show because no request has succeeded yet. */
  readonly isUnavailable = this.unavailable.asReadonly();
  readonly status = this.connectionStatus.asReadonly();

  start(): void {
    if (this.isStarted) {
      return;
    }

    this.isStarted = true;
    this.hub.on('QuotesUpdated', (snapshot: QuoteSnapshot) => this.receive(snapshot));
    this.hub.onreconnecting(() => this.handleDisconnection());
    this.hub.onreconnected(() => this.handleConnection());
    this.hub.onclose(() => this.reconnect(0));
    this.load();
    void this.connect(0);
  }

  // Automatic reconnection covers neither the first connection nor one closed by the server.
  private async connect(attempt: number): Promise<void> {
    try {
      await this.hub.start();
      this.handleConnection();
    } catch {
      this.reconnect(attempt);
    }
  }

  private reconnect(attempt: number): void {
    this.handleDisconnection();
    setTimeout(() => void this.connect(attempt + 1), retryDelayMs(attempt));
  }

  private handleConnection(): void {
    clearTimeout(this.pollingTimer);
    this.pollingTimer = undefined;
    this.connectionStatus.set('live');
    // Updates published while disconnected were lost.
    this.load();
  }

  private handleDisconnection(): void {
    if (this.connectionStatus() !== 'polling') {
      this.connectionStatus.set('reconnecting');
    }

    this.pollingTimer ??= setTimeout(() => this.poll(), POLLING_AFTER_MS);
  }

  private poll(): void {
    this.connectionStatus.set('polling');
    this.load();
    this.pollingTimer = setTimeout(() => this.poll(), POLLING_INTERVAL_MS);
  }

  private load(): void {
    this.api.getLatest().subscribe({
      next: ({ snapshot, ageMs }) => this.receive(snapshot, ageMs),
      // With quotes on screen a failure changes nothing: they age and are then marked as stale.
      error: () => this.retryWhileEmpty(),
    });
  }

  private receive(snapshot: QuoteSnapshot, ageMs = 0): void {
    this.store.apply(snapshot, ageMs);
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
