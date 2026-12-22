import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { FlashOnChange } from './flash-on-change';

@Component({
  imports: [FlashOnChange],
  template: '<span [appFlashOnChange]="price()">price</span>',
})
class Host {
  readonly price = signal(5);
}

describe('FlashOnChange', () => {
  it('highlights a rise and a fall, but not the first price', async () => {
    const fixture = TestBed.createComponent(Host);
    const animate = vi.fn();
    fixture.nativeElement.querySelector('span').animate = animate;
    await fixture.whenStable();
    expect(animate).not.toHaveBeenCalled();

    fixture.componentInstance.price.set(6);
    await fixture.whenStable();
    fixture.componentInstance.price.set(4);
    await fixture.whenStable();

    expect(animate.mock.calls.map(([frames]) => frames[0].backgroundColor)).toEqual([
      'var(--flash-rise)',
      'var(--flash-fall)',
    ]);
  });
});
