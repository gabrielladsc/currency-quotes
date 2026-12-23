const timeFormat = new Intl.DateTimeFormat('pt-BR', { hour: '2-digit', minute: '2-digit' });
const preciseTimeFormat = new Intl.DateTimeFormat('pt-BR', {
  hour: '2-digit',
  minute: '2-digit',
  second: '2-digit',
});
const dayFormat = new Intl.DateTimeFormat('pt-BR', { day: '2-digit', month: '2-digit' });

export function formatTime(instant: string): string {
  return timeFormat.format(new Date(instant));
}

export function formatDay(instant: string): string {
  return dayFormat.format(new Date(instant));
}

/** `HH:mm`, preceded by `dd/MM` when the quote is not from today. */
export function formatQuoteTime(instant: string, now = new Date()): string {
  const time = formatTime(instant);
  const isToday = new Date(instant).toDateString() === now.toDateString();

  return isToday ? time : `${formatDay(instant)} ${time}`;
}

export function formatPreciseTime(instant: string): string {
  return preciseTimeFormat.format(new Date(instant));
}
