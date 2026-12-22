import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

const percentageFormat = new Intl.NumberFormat('pt-BR', {
  minimumFractionDigits: 2,
  maximumFractionDigits: 2,
});

/** Rise and fall never rely on color alone: there is always an arrow and a sign. */
@Component({
  selector: 'app-change-indicator',
  template: '{{ text() }}',
  styles: `
    :host {
      white-space: nowrap;
      color: var(--rise);
    }
    :host(.fall) {
      color: var(--fall);
    }
  `,
  host: { '[class.fall]': 'percentage() < 0' },
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ChangeIndicator {
  readonly percentage = input.required<number>();

  protected readonly text = computed(() => {
    const percentage = this.percentage();
    const prefix = percentage < 0 ? '▼ −' : '▲ +';
    return `${prefix}${percentageFormat.format(Math.abs(percentage))}%`;
  });
}
