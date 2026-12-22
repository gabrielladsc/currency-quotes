import { formatQuoteTime } from './time';

describe('formatQuoteTime', () => {
  const now = new Date(2026, 11, 22, 15, 0);

  it('shows only the time for a quote from today', () => {
    expect(formatQuoteTime(new Date(2026, 11, 22, 9, 5).toISOString(), now)).toBe('09:05');
  });

  it('adds the day for an older quote', () => {
    expect(formatQuoteTime(new Date(2026, 11, 18, 18, 30).toISOString(), now)).toBe('18/12 18:30');
  });
});
