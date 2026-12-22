import { Routes } from '@angular/router';
import { NotFoundPage } from './features/not-found/not-found-page';

export const routes: Routes = [{ path: '**', component: NotFoundPage }];
