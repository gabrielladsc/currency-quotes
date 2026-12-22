export interface Quote {
  currencyCode: string;
  name: string;
  bid: number;
  ask: number;
  high: number;
  low: number;
  changePercentage: number;
  quotedAt: string;
}

export interface QuoteSnapshot {
  fetchedAt: string;
  isStale: boolean;
  quotes: Quote[];
}
