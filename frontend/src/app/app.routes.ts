import { Routes } from '@angular/router';
import { guestGuard } from './features/auth/guest.guard';
import { NotFoundPage } from './features/not-found/not-found-page';
import { QuotesPage } from './features/quotes/quotes-page';

export const routes: Routes = [
  { path: '', component: QuotesPage },
  {
    path: 'moedas/:code',
    // Loaded on demand, together with the chart library.
    loadComponent: () => import('./features/history/history-page').then((page) => page.HistoryPage),
  },
  {
    path: 'entrar',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/auth/login-page').then((page) => page.LoginPage),
  },
  {
    path: 'cadastro',
    canActivate: [guestGuard],
    loadComponent: () => import('./features/auth/register-page').then((page) => page.RegisterPage),
  },
  { path: '**', component: NotFoundPage },
];
