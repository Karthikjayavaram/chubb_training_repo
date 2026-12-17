import { Directive, input, signal } from '@angular/core';

@Directive({
  selector: '[appFontEnlarge]',
  host : {
     '(mouseenter)': 'isHovered.set(true)',
    '(mouseleave)': 'isHovered.set(false)',
       '[style.fontSize]': 'isHovered() ? appFontEnlarge() : null'
  }
})
export class FontEnlarge {

    appFontEnlarge = input('20px');

    isHovered = signal(false);
}
