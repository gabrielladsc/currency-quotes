import { Quote } from '../../shared/models/quote';

/** Ignores case and accents, so that "dolar" finds "Dólar". */
const normalize = (text: string) =>
  text
    .normalize('NFD')
    .replace(/\p{Diacritic}/gu, '')
    .toLowerCase();

export function searchQuotes(quotes: Quote[], term: string): Quote[] {
  const wanted = normalize(term.trim());
  return quotes.filter((quote) =>
    normalize(`${quote.currencyCode} ${quote.name}`).includes(wanted),
  );
}
