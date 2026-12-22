import { Injectable, signal } from '@angular/core';

export const NOTIFICATION_DURATION_MS = 4_500;

export interface Notification {
  text: string;
  link?: { label: string; path: string };
}

/** One short message at a time, which leaves by itself. */
@Injectable({ providedIn: 'root' })
export class Notifier {
  private readonly message = signal<Notification | null>(null);
  private timer?: ReturnType<typeof setTimeout>;

  readonly current = this.message.asReadonly();

  show(notification: Notification): void {
    clearTimeout(this.timer);
    this.message.set(notification);
    this.timer = setTimeout(() => this.dismiss(), NOTIFICATION_DURATION_MS);
  }

  dismiss(): void {
    this.message.set(null);
  }
}
