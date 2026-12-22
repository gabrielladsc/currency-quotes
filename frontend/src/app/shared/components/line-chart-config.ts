import type { ChartConfiguration } from 'chart.js';

export interface LineChartData {
  labels: string[];
  amounts: number[];
  formatAmount: (amount: number) => string;
}

export interface LineChartColors {
  rise: string;
  fall: string;
  muted: string;
  divider: string;
}

/**
 * An area chart colored by the rise or fall between its first and last points,
 * with a dashed line at the first amount as the reference.
 */
export function buildLineChartConfig(
  { labels, amounts, formatAmount }: LineChartData,
  colors: LineChartColors,
): ChartConfiguration<'line'> {
  const color = amounts[amounts.length - 1] >= amounts[0] ? colors.rise : colors.fall;

  return {
    type: 'line',
    data: {
      labels,
      datasets: [
        {
          data: amounts,
          borderColor: color,
          backgroundColor: `color-mix(in srgb, ${color} 10%, transparent)`,
          borderWidth: 2,
          pointRadius: 0,
          pointHoverRadius: 5,
          pointBackgroundColor: color,
          fill: 'start',
        },
        {
          data: amounts.map(() => amounts[0]),
          borderColor: colors.muted,
          borderDash: [2, 4],
          borderWidth: 1,
          pointRadius: 0,
          pointHoverRadius: 0,
        },
      ],
    },
    options: {
      animation: false,
      maintainAspectRatio: false,
      interaction: { mode: 'index', intersect: false },
      plugins: {
        legend: { display: false },
        tooltip: {
          displayColors: false,
          filter: (item) => item.datasetIndex === 0,
          callbacks: { label: (item) => formatAmount(Number(item.raw)) },
        },
      },
      scales: {
        x: {
          grid: { display: false },
          ticks: { color: colors.muted, maxTicksLimit: 4, maxRotation: 0 },
        },
        y: {
          grid: { color: colors.divider },
          ticks: {
            color: colors.muted,
            maxTicksLimit: 4,
            callback: (amount) => formatAmount(Number(amount)),
          },
        },
      },
    },
  };
}
