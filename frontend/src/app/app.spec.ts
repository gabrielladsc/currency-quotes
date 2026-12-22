import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';

describe('App', () => {
  it('shows the application title in the top bar', async () => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(App);

    await fixture.whenStable();

    expect(fixture.nativeElement.querySelector('header').textContent).toContain(
      'Cotação de Moedas',
    );
  });
});
