import { retryDelayMs } from './retry-delay';

describe('retryDelayMs', () => {
  it('grows with each attempt up to a limit', () => {
    expect([0, 1, 2, 10].map((attempt) => retryDelayMs(attempt, 1))).toEqual([
      1000, 2000, 4000, 30000,
    ]);
  });

  it('spreads clients over half of the delay', () => {
    expect(retryDelayMs(3, 0)).toBe(4000);
  });
});
