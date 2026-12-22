import { Routes } from '@angular/router';
import { NotFoundPage } from './features/not-found/not-found-page';
import { QuotesPage } from './features/quotes/quotes-page';

export const routes: Routes = [
  { path: '', component: QuotesPage },
  { path: '**', component: NotFoundPage },
];
