const CRYPTOCURRENCY_CODES = new Set(['BTC', 'ETH']);

/**
 * Cryptocurrencies use cents. Other currencies worth at least one real use four decimals,
 * and cheaper ones keep four significant digits so that their movement stays visible.
 */
export function formatPrice(currencyCode: string, amount: number): string {
  const precision: Intl.NumberFormatOptions = CRYPTOCURRENCY_CODES.has(currencyCode)
    ? { minimumFractionDigits: 2, maximumFractionDigits: 2 }
    : amount >= 1
      ? { minimumFractionDigits: 4, maximumFractionDigits: 4 }
      : { minimumSignificantDigits: 4, maximumSignificantDigits: 4 };

  return new Intl.NumberFormat('pt-BR', {
    style: 'currency',
    currency: 'BRL',
    ...precision,
  }).format(amount);
}
