import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { QuoteRow } from './quote-row';

describe('QuoteRow', () => {
  it('shows the price, the fall with sign and arrow, and the icon of the currency', async () => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(QuoteRow);
    fixture.componentRef.setInput('quote', {
      currencyCode: 'USD',
      name: 'Dólar americano',
      bid: 5.6618,
      ask: 5.6626,
      high: 5.6777,
      low: 5.6419,
      changePercentage: -0.12,
      quotedAt: new Date().toISOString(),
    });

    await fixture.whenStable();

    const row: HTMLElement = fixture.nativeElement;
    expect(row.textContent).toContain('Dólar americano');
    expect(row.textContent).toContain('5,6618');
    expect(row.textContent).toContain('▼ −0,12%');
    expect(row.querySelector('img')?.getAttribute('src')).toBe('flags/us.svg');
    expect(row.querySelector('a')?.getAttribute('href')).toBe('/moedas/USD');
  });
});
