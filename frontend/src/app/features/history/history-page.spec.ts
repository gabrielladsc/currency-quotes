import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { CHART_FACTORY } from '../../shared/components/line-chart';
import { HistoryPage } from './history-page';

describe('HistoryPage', () => {
  let fixture: ComponentFixture<HistoryPage>;
  let http: HttpTestingController;
  const text = () => fixture.nativeElement.textContent as string;
  const url = (period: string) => `/api/quotes/USD/history?period=${period}`;
  const history = {
    currencyCode: 'USD',
    period: '30d',
    points: [{ quotedAt: '2026-12-21T22:00:00Z', bid: 5, high: 6, low: 4 }],
  };

  beforeEach(async () => {
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: CHART_FACTORY, useValue: () => ({ destroy: () => undefined }) },
      ],
    });
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(HistoryPage);
    fixture.componentRef.setInput('code', 'usd');
    await fixture.whenStable();
  });

  const answer = async (period: string, body: object, status = 200) => {
    http.expectOne(url(period)).flush(body, { status, statusText: String(status) });
    await fixture.whenStable();
  };

  it('shows 30 days first and loads another period when chosen', async () => {
    await answer('30d', history);
    expect(text()).toContain('Maior no período');

    const buttons: HTMLButtonElement[] = [...fixture.nativeElement.querySelectorAll('button')];
    buttons.find((button) => button.textContent?.includes('7 dias'))!.click();
    await fixture.whenStable();
    await answer('7d', { ...history, points: [] });

    expect(text()).toContain('Ainda não há histórico para este período.');
  });

  it('offers to try again after a failure', async () => {
    await answer('30d', {}, 500);
    expect(text()).toContain('Não foi possível carregar o histórico.');

    fixture.nativeElement.querySelector('.empty button').click();
    await fixture.whenStable();
    await answer('30d', history);

    expect(text()).toContain('Maior no período');
  });

  it('treats an unsupported currency as a missing page', async () => {
    await answer('30d', {}, 404);

    expect(text()).toContain('Página não encontrada.');
  });
});
