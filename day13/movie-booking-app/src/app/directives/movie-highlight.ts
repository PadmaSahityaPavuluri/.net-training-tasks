import { Directive, ElementRef, HostListener } from '@angular/core';

@Directive({
  selector: '[appMovieHighlight]',
  standalone: true
})
export class MovieHighlight {

  constructor(private el: ElementRef) {}

  @HostListener('mouseenter')
  onMouseEnter() {
    this.el.nativeElement.style.backgroundColor = '#fff3cd';
  }

  @HostListener('mouseleave')
  onMouseLeave() {
    this.el.nativeElement.style.backgroundColor = 'white';
  }
}