import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';

@Component({
  selector: 'app-favorite-button',
  template: `
    <button
      type="button"
      [attr.aria-pressed]="isFavorite()"
      [attr.aria-label]="
        isFavorite()
          ? 'Remover ' + currencyCode() + ' das favoritas'
          : 'Adicionar ' + currencyCode() + ' às favoritas'
      "
      (click)="toggled.emit()"
    >
      <svg viewBox="0 0 24 24" aria-hidden="true">
        <path d="M12 3.5l2.6 5.4 5.9.8-4.3 4.1 1.1 5.9-5.3-2.9-5.3 2.9 1.1-5.9-4.3-4.1 5.9-.8z" />
      </svg>
    </button>
  `,
  styles: `
    button {
      display: inline-grid;
      place-items: center;
      width: 40px;
      height: 40px;
      border: 0;
      border-radius: 50%;
      background: none;
      color: var(--muted);
      cursor: pointer;
    }
    button:hover {
      background: var(--hover);
    }
    button[aria-pressed='true'] {
      color: #e8a100;
    }
    svg {
      width: 20px;
      height: 20px;
      fill: none;
      stroke: currentColor;
      stroke-width: 1.8;
    }
    button[aria-pressed='true'] svg {
      fill: currentColor;
    }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FavoriteButton {
  readonly currencyCode = input.required<string>();
  readonly isFavorite = input.required<boolean>();
  readonly toggled = output<void>();
}
