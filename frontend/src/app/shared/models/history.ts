export type HistoryPeriod = '24h' | '7d' | '30d' | '90d';

export interface HistoryPoint {
  quotedAt: string;
  bid: number;
  /** Null for the intraday points of the 24-hour period. */
  high: number | null;
  low: number | null;
}

export interface QuoteHistory {
  currencyCode: string;
  period: HistoryPeriod;
  points: HistoryPoint[];
}
