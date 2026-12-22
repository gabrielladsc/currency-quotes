import { formatPrice } from './price';

describe('formatPrice', () => {
  it.each([
    ['USD', 5.6618, 'R$ 5,6618'],
    ['ARS', 0.003476, 'R$ 0,003476'],
    ['CNY', 0.7804, 'R$ 0,7804'],
    ['BTC', 512340.5, 'R$ 512.340,50'],
  ])('formats %s', (currencyCode, amount, expected) => {
    expect(formatPrice(currencyCode, amount).replace(/\s/g, ' ')).toBe(expected);
  });
});
