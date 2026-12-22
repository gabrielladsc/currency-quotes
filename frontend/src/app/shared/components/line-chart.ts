import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  effect,
  ElementRef,
  inject,
  InjectionToken,
  input,
  signal,
  viewChild,
} from '@angular/core';
import {
  CategoryScale,
  Chart,
  ChartConfiguration,
  Filler,
  LinearScale,
  LineController,
  LineElement,
  PointElement,
  Tooltip,
} from 'chart.js';
import { buildLineChartConfig, LineChartColors } from './line-chart-config';

export interface ChartHandle {
  destroy(): void;
}

export type ChartFactory = (
  canvas: HTMLCanvasElement,
  config: ChartConfiguration<'line'>,
) => ChartHandle;

export const CHART_FACTORY = new InjectionToken<ChartFactory>('CHART_FACTORY', {
  providedIn: 'root',
  factory: () => {
    Chart.register(
      CategoryScale,
      Filler,
      LinearScale,
      LineController,
      LineElement,
      PointElement,
      Tooltip,
    );
    return (canvas, config) => new Chart(canvas, config);
  },
});

@Component({
  selector: 'app-line-chart',
  template: '<canvas #canvas role="img" [attr.aria-label]="description()"></canvas>',
  styles: `
    :host {
      display: block;
      position: relative;
      height: 300px;
    }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LineChart {
  readonly labels = input.required<string[]>();
  readonly amounts = input.required<number[]>();
  readonly formatAmount = input.required<(amount: number) => string>();
  readonly description = input.required<string>();

  private readonly canvas = viewChild.required<ElementRef<HTMLCanvasElement>>('canvas');
  private readonly colorScheme = signal(0);

  constructor() {
    const createChart = inject(CHART_FACTORY);

    effect((onCleanup) => {
      // The canvas does not inherit style changes, so a new theme means a new chart.
      this.colorScheme();
      const canvas = this.canvas().nativeElement;
      const config = buildLineChartConfig(
        { labels: this.labels(), amounts: this.amounts(), formatAmount: this.formatAmount() },
        readColors(canvas),
      );
      const chart = createChart(canvas, config);
      onCleanup(() => chart.destroy());
    });

    const darkScheme = window.matchMedia?.('(prefers-color-scheme: dark)');
    const redraw = () => this.colorScheme.update((count) => count + 1);
    darkScheme?.addEventListener('change', redraw);
    inject(DestroyRef).onDestroy(() => darkScheme?.removeEventListener('change', redraw));
  }
}

function readColors(element: Element): LineChartColors {
  const style = getComputedStyle(element);
  const read = (name: string) => style.getPropertyValue(name).trim();
  return {
    rise: read('--rise'),
    fall: read('--fall'),
    muted: read('--muted'),
    divider: read('--divider'),
  };
}
