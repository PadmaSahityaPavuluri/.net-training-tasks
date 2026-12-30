
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { finalize } from 'rxjs/operators';

import { ShowService } from '../../services/show';
import { Show } from '../../models/show.model';

@Component({
  selector: 'app-show-details',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './show-details.html',
  styleUrl: './show-details.css'
})
export class ShowDetails implements OnInit {

  private route = inject(ActivatedRoute);
  private showService = inject(ShowService);
  private cdr = inject(ChangeDetectorRef);

  show: Show | null = null;

  loading = false;
  errorMessage = '';

  ngOnInit(): void {

    const id = Number(
      this.route.snapshot.paramMap.get('id')
    );

    console.log('Selected Show ID:', id);

    if (!id || Number.isNaN(id)) {
      this.errorMessage = 'Invalid TV show ID.';
      return;
    }

    this.loadShowDetails(id);
  }

  loadShowDetails(id: number): void {

    this.loading = true;
    this.errorMessage = '';
    this.show = null;

    this.cdr.detectChanges();

    console.log('Loading show details...');

    this.showService.getShowById(id)
      .pipe(
        finalize(() => {

          this.loading = false;

          console.log(
            'Details loading completed:',
            this.loading
          );

          this.cdr.detectChanges();

        })
      )
      .subscribe({

        next: (data: Show) => {

          this.show = data;

          console.log('Show details received:', data);
          console.log('Show name:', this.show.name);

          this.cdr.detectChanges();

        },

        error: (error) => {

          console.error('Show details API error:', error);

          this.errorMessage =
            'Unable to load show details. Please try again.';

          this.cdr.detectChanges();

        }

      });
  }
}
