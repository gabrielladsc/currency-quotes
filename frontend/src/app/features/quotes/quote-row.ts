import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ChangeIndicator } from '../../shared/components/change-indicator';
import { CurrencyFlag } from '../../shared/components/currency-flag';
import { FavoriteButton } from '../../shared/components/favorite-button';
import { FlashOnChange } from '../../shared/directives/flash-on-change';
import { formatPrice } from '../../shared/formatting/price';
import { formatQuoteTime } from '../../shared/formatting/time';
import { Quote } from '../../shared/models/quote';

@Component({
  selector: 'app-quote-row',
  imports: [ChangeIndicator, CurrencyFlag, FavoriteButton, FlashOnChange, RouterLink],
  templateUrl: './quote-row.html',
  styleUrl: './quote-row.css',
  host: { role: 'row', class: 'quote-grid' },
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class QuoteRow {
  readonly quote = input.required<Quote>();
  readonly isFavorite = input(false);
  readonly favoriteToggled = output<void>();

  protected readonly prices = computed(() => {
    const quote = this.quote();
    const format = (amount: number) => formatPrice(quote.currencyCode, amount);
    return {
      bid: format(quote.bid),
      ask: format(quote.ask),
      low: format(quote.low),
      high: format(quote.high),
    };
  });

  protected readonly time = computed(() => formatQuoteTime(this.quote().quotedAt));
}
