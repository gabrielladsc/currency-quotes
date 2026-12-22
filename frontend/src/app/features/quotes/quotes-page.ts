import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { FavoritesStore } from '../../core/favorites/favorites-store';
import { QuoteFeed } from '../../core/quotes/quote-feed';
import { QuoteStore } from '../../core/quotes/quote-store';
import { formatPreciseTime } from '../../shared/formatting/time';
import { arrangeQuotes } from './arrange-quotes';
import { QuoteRow } from './quote-row';
import { searchQuotes } from './search-quotes';

@Component({
  selector: 'app-quotes-page',
  imports: [QuoteRow],
  templateUrl: './quotes-page.html',
  styleUrl: './quotes-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class QuotesPage {
  protected readonly store = inject(QuoteStore);
  protected readonly feed = inject(QuoteFeed);
  protected readonly favorites = inject(FavoritesStore);
  protected readonly searchTerm = signal('');
  protected readonly onlyFavorites = signal(false);
  protected readonly skeletonRows = Array.from({ length: 9 }, (_, index) => index);

  protected readonly visibleQuotes = computed(() =>
    arrangeQuotes(
      searchQuotes(this.store.snapshot()?.quotes ?? [], this.searchTerm()),
      this.favorites.codes(),
      this.onlyFavorites(),
    ),
  );

  protected readonly lastCheck = computed(() => {
    const snapshot = this.store.snapshot();
    return snapshot ? formatPreciseTime(snapshot.fetchedAt) : '';
  });
}
