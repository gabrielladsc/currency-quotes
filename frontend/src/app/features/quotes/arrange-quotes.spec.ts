import { Quote } from '../../shared/models/quote';
import { arrangeQuotes } from './arrange-quotes';

describe('arrangeQuotes', () => {
  const quotes = ['USD', 'EUR', 'BTC'].map((currencyCode) => ({ currencyCode }) as Quote);
  const codes = (arranged: Quote[]) => arranged.map((quote) => quote.currencyCode);

  it('puts favorites first without changing the rest', () => {
    expect(codes(arrangeQuotes(quotes, new Set(['BTC']), false))).toEqual(['BTC', 'USD', 'EUR']);
  });

  it('can keep only the favorites', () => {
    expect(codes(arrangeQuotes(quotes, new Set(['EUR']), true))).toEqual(['EUR']);
  });
});
