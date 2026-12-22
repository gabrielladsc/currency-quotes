import { TestBed } from '@angular/core/testing';
import { CHART_FACTORY, LineChart } from './line-chart';
import { buildLineChartConfig } from './line-chart-config';

const colors = { rise: 'green', fall: 'red', muted: 'gray', divider: 'silver' };
const formatAmount = (amount: number) => `R$ ${amount}`;

describe('buildLineChartConfig', () => {
  const configFor = (amounts: number[]) =>
    buildLineChartConfig({ labels: amounts.map(String), amounts, formatAmount }, colors);

  it('takes the color of the movement in the period', () => {
    expect(configFor([1, 2]).data.datasets[0].borderColor).toBe('green');
    expect(configFor([2, 1]).data.datasets[0].borderColor).toBe('red');
  });

  it('draws the reference line at the first amount', () => {
    expect(configFor([5, 6, 7]).data.datasets[1].data).toEqual([5, 5, 5]);
  });
});

describe('LineChart', () => {
  it('replaces the chart when the amounts change and destroys it with the component', async () => {
    const destroy = vi.fn();
    const createChart = vi.fn(() => ({ destroy }));
    TestBed.configureTestingModule({
      providers: [{ provide: CHART_FACTORY, useValue: createChart }],
    });
    const fixture = TestBed.createComponent(LineChart);
    fixture.componentRef.setInput('labels', ['a', 'b']);
    fixture.componentRef.setInput('amounts', [1, 2]);
    fixture.componentRef.setInput('formatAmount', formatAmount);
    fixture.componentRef.setInput('description', 'Gráfico');
    await fixture.whenStable();

    fixture.componentRef.setInput('amounts', [2, 3]);
    await fixture.whenStable();
    fixture.destroy();

    expect(createChart).toHaveBeenCalledTimes(2);
    expect(destroy).toHaveBeenCalledTimes(2);
  });
});
