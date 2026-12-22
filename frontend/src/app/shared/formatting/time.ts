const timeFormat = new Intl.DateTimeFormat('pt-BR', { hour: '2-digit', minute: '2-digit' });
const preciseTimeFormat = new Intl.DateTimeFormat('pt-BR', {
  hour: '2-digit',
  minute: '2-digit',
  second: '2-digit',
});
const dayFormat = new Intl.DateTimeFormat('pt-BR', { day: '2-digit', month: '2-digit' });

/** `HH:mm`, preceded by `dd/MM` when the quote is not from today. */
export function formatQuoteTime(instant: string, now = new Date()): string {
  const date = new Date(instant);
  const time = timeFormat.format(date);

  return date.toDateString() === now.toDateString() ? time : `${dayFormat.format(date)} ${time}`;
}

export function formatPreciseTime(instant: string): string {
  return preciseTimeFormat.format(new Date(instant));
}
