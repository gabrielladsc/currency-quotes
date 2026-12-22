import { Directive, effect, ElementRef, inject, input } from '@angular/core';

const FLASH_DURATION_MS = 1200;

/** Briefly highlights the element when the amount goes up or down. */
@Directive({ selector: '[appFlashOnChange]' })
export class FlashOnChange {
  readonly appFlashOnChange = input.required<number>();

  constructor() {
    const element: HTMLElement = inject(ElementRef).nativeElement;
    let previous: number | undefined;

    effect(() => {
      const amount = this.appFlashOnChange();
      const before = previous;
      previous = amount;
      const prefersReducedMotion = window.matchMedia?.('(prefers-reduced-motion: reduce)')?.matches;
      if (before === undefined || before === amount || prefersReducedMotion) {
        return;
      }

      const color = amount > before ? 'var(--flash-rise)' : 'var(--flash-fall)';
      element.animate?.([{ backgroundColor: color }, { backgroundColor: 'transparent' }], {
        duration: FLASH_DURATION_MS,
        easing: 'ease-out',
      });
    });
  }
}
