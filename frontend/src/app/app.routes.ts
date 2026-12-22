import { Routes } from '@angular/router';
import { NotFoundPage } from './features/not-found/not-found-page';
import { QuotesPage } from './features/quotes/quotes-page';

export const routes: Routes = [
  { path: '', component: QuotesPage },
  {
    path: 'moedas/:code',
    // Loaded on demand, together with the chart library.
    loadComponent: () => import('./features/history/history-page').then((m) => m.HistoryPage),
  },
  { path: '**', component: NotFoundPage },
];
