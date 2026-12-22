import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { Router, RouterLink, RouterOutlet } from '@angular/router';
import { SessionStore } from './core/auth/session-store';
import { Notifier } from './core/notifications/notifier';
import { QuoteFeed } from './core/quotes/quote-feed';
import { QuoteStore } from './core/quotes/quote-store';

@Component({
  selector: 'app-root',
  imports: [RouterLink, RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
  private readonly feed = inject(QuoteFeed);
  private readonly store = inject(QuoteStore);
  private readonly router = inject(Router);
  protected readonly sessions = inject(SessionStore);
  protected readonly notifier = inject(Notifier);

  protected readonly connection = computed(() => {
    switch (this.feed.status()) {
      case 'connecting':
        return { label: 'Conectando…', isWarning: true };
      case 'reconnecting':
        return { label: 'Reconectando…', isWarning: true };
      case 'polling':
        return { label: 'Atualização a cada minuto', isWarning: true };
      case 'live':
        return this.store.isStale()
          ? { label: 'Desatualizado', isWarning: true }
          : { label: 'Ao vivo', isWarning: false };
    }
  });

  constructor() {
    this.feed.start();
  }

  protected signOut(): void {
    this.sessions.end();
    void this.router.navigateByUrl('/');
  }
}
