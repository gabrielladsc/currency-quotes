import { labelPoints, summarizeHistory } from './summarize-history';

describe('summarizeHistory', () => {
  const point = (bid: number, high: number | null = null, low: number | null = null) => ({
    quotedAt: new Date(2026, 11, 22, 14, 5).toISOString(),
    bid,
    high,
    low,
  });

  it('uses the daily extremes and compares the last price with the first', () => {
    const summary = summarizeHistory([point(4, 6, 3), point(5, 5.5, 4.5)]);

    expect(summary).toEqual({ highest: 6, lowest: 3, changePercentage: 25 });
  });

  it('falls back to the price for intraday points', () => {
    expect(summarizeHistory([point(4), point(5)]).highest).toBe(5);
  });

  it('labels intraday points by time and daily points by date', () => {
    expect(labelPoints([point(1)], '24h')).toEqual(['14:05']);
    expect(labelPoints([point(1)], '30d')).toEqual(['22/12']);
  });
});
