import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { QuoteFeed } from '../../core/quotes/quote-feed';
import { QuoteStore } from '../../core/quotes/quote-store';
import { Quote } from '../../shared/models/quote';
import { QuotesPage } from './quotes-page';

describe('QuotesPage', () => {
  const isUnavailable = signal(false);

  const quote = (currencyCode: string, name: string): Quote => ({
    currencyCode,
    name,
    bid: 5,
    ask: 5,
    high: 5,
    low: 5,
    changePercentage: 0,
    quotedAt: new Date().toISOString(),
  });

  const snapshot = (isStale = false) => ({
    fetchedAt: new Date().toISOString(),
    isStale,
    quotes: [quote('USD', 'Dólar americano'), quote('EUR', 'Euro')],
  });

  let fixture: ComponentFixture<QuotesPage>;
  const text = () => fixture.nativeElement.textContent as string;

  beforeEach(async () => {
    isUnavailable.set(false);
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: QuoteFeed, useValue: { isUnavailable } },
      ],
    });
    fixture = TestBed.createComponent(QuotesPage);
    await fixture.whenStable();
  });

  const search = async (term: string) => {
    const input: HTMLInputElement = fixture.nativeElement.querySelector('input');
    input.value = term;
    input.dispatchEvent(new Event('input'));
    await fixture.whenStable();
  };

  it('shows a loading state and then says when quotes are unavailable', async () => {
    expect(text()).toContain('Carregando');

    isUnavailable.set(true);
    await fixture.whenStable();

    expect(text()).toContain('As cotações ainda não estão disponíveis');
  });

  it('filters by name ignoring accents, and says when nothing matches', async () => {
    TestBed.inject(QuoteStore).apply(snapshot());
    await fixture.whenStable();

    await search('dolar');
    expect(fixture.nativeElement.querySelectorAll('app-quote-row')).toHaveLength(1);
    await search('xyz');

    expect(text()).toContain('Nenhuma moeda encontrada.');
  });

  it('explains how to choose favorites when there are none', async () => {
    TestBed.inject(QuoteStore).apply(snapshot());
    await fixture.whenStable();
    const tabs: HTMLButtonElement[] = [...fixture.nativeElement.querySelectorAll('.tabs button')];

    tabs[1].click();
    await fixture.whenStable();

    expect(text()).toContain('Você ainda não escolheu favoritas.');
  });

  it('warns when the quotes are stale', async () => {
    TestBed.inject(QuoteStore).apply(snapshot(true));
    await fixture.whenStable();

    expect(text()).toContain('Cotações desatualizadas');
  });
});
