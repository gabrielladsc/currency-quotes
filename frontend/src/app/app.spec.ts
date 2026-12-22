import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';
import { ConnectionStatus, QuoteFeed } from './core/quotes/quote-feed';

describe('App', () => {
  it('shows the title and follows the state of the connection', async () => {
    const status = signal<ConnectionStatus>('live');
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        { provide: QuoteFeed, useValue: { status, start: () => undefined } },
      ],
    });
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    const header: HTMLElement = fixture.nativeElement.querySelector('header');
    expect(header.textContent).toContain('Cotação de Moedas');
    expect(header.textContent).toContain('Ao vivo');

    status.set('reconnecting');
    await fixture.whenStable();

    expect(header.textContent).toContain('Reconectando…');
  });
});
