import { Directive, ElementRef, Input, OnChanges } from '@angular/core';

@Directive({
  selector: '[appTrendingMovie]',
  standalone: true
})
export class TrendingMovie implements OnChanges {

  @Input() appTrendingMovie: number = 0;

  constructor(private el: ElementRef) {}

  ngOnChanges() {

    if (this.appTrendingMovie >= 8.5) {

      this.el.nativeElement.style.border = '3px solid gold';
      this.el.nativeElement.style.boxShadow = '0 0 12px gold';

    } else {

      this.el.nativeElement.style.border = '1px solid #dee2e6';
      this.el.nativeElement.style.boxShadow = 'none';

    }

  }
}