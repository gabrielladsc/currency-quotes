import { Quote } from '../../shared/models/quote';

/** Favorites come first; otherwise the order of the server is kept. */
export function arrangeQuotes(
  quotes: Quote[],
  favoriteCodes: ReadonlySet<string>,
  onlyFavorites: boolean,
): Quote[] {
  const isFavorite = (quote: Quote) => Number(favoriteCodes.has(quote.currencyCode));
  return quotes
    .filter((quote) => !onlyFavorites || isFavorite(quote))
    .sort((first, second) => isFavorite(second) - isFavorite(first));
}
