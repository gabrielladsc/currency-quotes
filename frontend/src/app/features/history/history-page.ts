import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject, input, signal } from '@angular/core';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { RouterLink } from '@angular/router';
import { catchError, map, Observable, of, startWith, switchMap } from 'rxjs';
import { FavoritesStore } from '../../core/favorites/favorites-store';
import { HistoryApi } from '../../core/history/history-api';
import { QuoteStore } from '../../core/quotes/quote-store';
import { ChangeIndicator } from '../../shared/components/change-indicator';
import { CurrencyFlag } from '../../shared/components/currency-flag';
import { FavoriteButton } from '../../shared/components/favorite-button';
import { LineChart } from '../../shared/components/line-chart';
import { FlashOnChange } from '../../shared/directives/flash-on-change';
import { formatPrice } from '../../shared/formatting/price';
import { formatQuoteTime } from '../../shared/formatting/time';
import { HistoryPeriod, HistoryPoint } from '../../shared/models/history';
import { labelPoints, summarizeHistory } from './summarize-history';

type HistoryState =
  | { status: 'loading' | 'error' | 'notFound' }
  | { status: 'loaded'; period: HistoryPeriod; points: HistoryPoint[] };

const PERIODS: { key: HistoryPeriod; label: string }[] = [
  { key: '24h', label: '24 horas' },
  { key: '7d', label: '7 dias' },
  { key: '30d', label: '30 dias' },
  { key: '90d', label: '90 dias' },
];

@Component({
  selector: 'app-history-page',
  imports: [ChangeIndicator, CurrencyFlag, FavoriteButton, FlashOnChange, LineChart, RouterLink],
  templateUrl: './history-page.html',
  styleUrl: './history-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class HistoryPage {
  /** Taken from the address. */
  readonly code = input.required<string>();

  private readonly api = inject(HistoryApi);
  private readonly store = inject(QuoteStore);
  protected readonly favorites = inject(FavoritesStore);

  protected readonly periods = PERIODS;
  protected readonly period = signal<HistoryPeriod>('30d');
  private readonly attempt = signal(0);

  protected readonly currencyCode = computed(() => this.code().toUpperCase());
  protected readonly quote = computed(() =>
    this.store.snapshot()?.quotes.find((quote) => quote.currencyCode === this.currencyCode()),
  );

  private readonly request = computed(() => ({
    currencyCode: this.currencyCode(),
    period: this.period(),
    attempt: this.attempt(),
  }));

  protected readonly history = toSignal(
    toObservable(this.request).pipe(
      switchMap(({ currencyCode, period }) => this.load(currencyCode, period)),
    ),
    { initialValue: { status: 'loading' } as HistoryState },
  );

  protected readonly chart = computed(() => {
    const history = this.history();
    if (history.status !== 'loaded' || history.points.length === 0) {
      return null;
    }

    return {
      labels: labelPoints(history.points, history.period),
      amounts: history.points.map((point) => point.bid),
      summary: summarizeHistory(history.points),
    };
  });

  protected readonly formatAmount = computed(() => {
    const currencyCode = this.currencyCode();
    return (amount: number) => formatPrice(currencyCode, amount);
  });

  protected readonly quoteTime = computed(() => {
    const quote = this.quote();
    if (!quote) {
      return '';
    }

    const time = formatQuoteTime(quote.quotedAt);
    // A time alone takes "das"; a date before it takes "de".
    return `Cotação ${time.includes('/') ? 'de' : 'das'} ${time}`;
  });

  protected retry(): void {
    this.attempt.update((count) => count + 1);
  }

  private load(currencyCode: string, period: HistoryPeriod): Observable<HistoryState> {
    return this.api.get(currencyCode, period).pipe(
      map(({ points }): HistoryState => ({ status: 'loaded', period, points })),
      catchError((error: HttpErrorResponse) =>
        of<HistoryState>({ status: error.status === 404 ? 'notFound' : 'error' }),
      ),
      startWith<HistoryState>({ status: 'loading' }),
    );
  }
}
