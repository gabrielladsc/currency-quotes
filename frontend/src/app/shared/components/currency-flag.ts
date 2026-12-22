import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

/** Files copied from open-source icon sets by the build. */
const ICON_NAMES: Record<string, string> = {
  USD: 'us',
  EUR: 'eu',
  GBP: 'gb',
  JPY: 'jp',
  CHF: 'ch',
  CAD: 'ca',
  AUD: 'au',
  CNY: 'cn',
  ARS: 'ar',
  MXN: 'mx',
  BTC: 'btc',
  ETH: 'eth',
};

@Component({
  selector: 'app-currency-flag',
  template: `
    @if (source(); as source) {
      <img [src]="source" alt="" width="28" height="28" />
    }
  `,
  styles: `
    :host {
      display: block;
      width: 28px;
      height: 28px;
      flex: none;
      overflow: hidden;
      border-radius: 50%;
      box-shadow: 0 0 0 1px var(--divider);
    }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CurrencyFlag {
  readonly currencyCode = input.required<string>();

  protected readonly source = computed(() => {
    const name = ICON_NAMES[this.currencyCode()];
    return name ? `flags/${name}.svg` : null;
  });
}
