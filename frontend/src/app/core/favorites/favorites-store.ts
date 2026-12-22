import { inject, Injectable, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable } from '@angular/core/rxjs-interop';
import { catchError, finalize, of, startWith, switchMap } from 'rxjs';
import { SessionStore } from '../auth/session-store';
import { Notifier } from '../notifications/notifier';
import { FavoritesApi } from './favorites-api';

/** The favorites of whoever is signed in. A change shows at once and is undone if it fails. */
@Injectable({ providedIn: 'root' })
export class FavoritesStore {
  private readonly api = inject(FavoritesApi);
  private readonly sessions = inject(SessionStore);
  private readonly notifier = inject(Notifier);
  private readonly favorites = signal<ReadonlySet<string>>(new Set());
  private readonly pending = new Set<string>();

  readonly codes = this.favorites.asReadonly();

  constructor() {
    toObservable(this.sessions.user)
      .pipe(
        switchMap((user) =>
          user
            ? this.api.get().pipe(
                catchError(() => {
                  this.notifier.show({ text: 'Não foi possível carregar as favoritas.' });
                  return of<string[]>([]);
                }),
                startWith<string[]>([]),
              )
            : of<string[]>([]),
        ),
        takeUntilDestroyed(),
      )
      .subscribe((codes) => this.favorites.set(new Set(codes)));
  }

  toggle(currencyCode: string): void {
    const user = this.sessions.user();
    if (!user) {
      this.notifier.show({
        text: 'Entre para salvar suas favoritas.',
        link: { label: 'Entrar', path: '/entrar' },
      });
      return;
    }

    // A second click waits for the first answer, so that requests cannot overtake each other.
    if (this.pending.has(currencyCode)) {
      return;
    }

    const isAdding = !this.favorites().has(currencyCode);
    this.mark(currencyCode, isAdding);
    this.pending.add(currencyCode);
    const request = isAdding ? this.api.add(currencyCode) : this.api.remove(currencyCode);
    request.pipe(finalize(() => this.pending.delete(currencyCode))).subscribe({
      error: () => {
        // Signed out meanwhile: there is nothing left to restore.
        if (this.sessions.user() === user) {
          this.mark(currencyCode, !isAdding);
          this.notifier.show({ text: 'Não foi possível salvar a favorita.' });
        }
      },
    });
  }

  private mark(currencyCode: string, isFavorite: boolean): void {
    const codes = new Set(this.favorites());
    if (isFavorite) {
      codes.add(currencyCode);
    } else {
      codes.delete(currencyCode);
    }

    this.favorites.set(codes);
  }
}
