const FIRST_DELAY_MS = 1_000;
const LONGEST_DELAY_MS = 30_000;

/** Doubles up to a limit, with jitter so that a restart does not bring every client back at once. */
export function retryDelayMs(previousAttempts: number, random = Math.random()): number {
  const delay = Math.min(FIRST_DELAY_MS * 2 ** previousAttempts, LONGEST_DELAY_MS);
  return delay / 2 + (delay / 2) * random;
}
