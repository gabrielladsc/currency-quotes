import { HistoryPeriod, HistoryPoint } from '../../shared/models/history';

export interface PeriodSummary {
  highest: number;
  lowest: number;
  changePercentage: number;
}

export function summarizeHistory(points: HistoryPoint[]): PeriodSummary {
  const first = points[0].bid;
  const last = points[points.length - 1].bid;
  return {
    highest: Math.max(...points.map((point) => point.high ?? point.bid)),
    lowest: Math.min(...points.map((point) => point.low ?? point.bid)),
    changePercentage: (last / first - 1) * 100,
  };
}

const timeFormat = new Intl.DateTimeFormat('pt-BR', { hour: '2-digit', minute: '2-digit' });
const dayFormat = new Intl.DateTimeFormat('pt-BR', { day: '2-digit', month: '2-digit' });

/** Intraday points are told apart by time, daily ones by date. */
export function labelPoints(points: HistoryPoint[], period: HistoryPeriod): string[] {
  const format = period === '24h' ? timeFormat : dayFormat;
  return points.map((point) => format.format(new Date(point.quotedAt)));
}
