
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { finalize } from 'rxjs/operators';

import { ShowService } from '../../services/show';
import { Show } from '../../models/show.model';
import { ShowCard } from '../show-card/show-card';

@Component({
  selector: 'app-shows',
  standalone: true,
  imports: [CommonModule, FormsModule, ShowCard],
  templateUrl: './shows.html',
  styleUrl: './shows.css'
})
export class Shows implements OnInit {

  private showService = inject(ShowService);
  private cdr = inject(ChangeDetectorRef);

  shows: Show[] = [];

  searchText = '';
  selectedLanguage = '';
  selectedGenre = '';
  selectedRating = '';
  selectedStatus = '';

  loading = false;
  errorMessage = '';

  private requestId = 0;

  ngOnInit(): void {
    this.loadShows();
  }

  loadShows(): void {
    const currentRequest = ++this.requestId;

    this.loading = true;
    this.errorMessage = '';

    this.cdr.detectChanges();

    console.log('Loading all shows...');

    this.showService.getAllShows()
      .pipe(
        finalize(() => {
          if (currentRequest === this.requestId) {
            this.loading = false;
            console.log('Shows loading completed:', this.loading);
            this.cdr.detectChanges();
          }
        })
      )
      .subscribe({
        next: (data: Show[]) => {
          if (currentRequest !== this.requestId) return;

          this.shows = data;
          console.log('Shows loaded:', this.shows.length);

          this.cdr.detectChanges();
        },
        error: (error) => {
          if (currentRequest !== this.requestId) return;

          console.error('API Error:', error);
          this.errorMessage = 'Unable to load TV shows. Please try again.';

          this.cdr.detectChanges();
        }
      });
  }

  searchShows(): void {
    const query = this.searchText.trim();

    if (!query) {
      this.loadShows();
      return;
    }

    const currentRequest = ++this.requestId;

    this.loading = true;
    this.errorMessage = '';

    this.selectedLanguage = '';
    this.selectedGenre = '';
    this.selectedRating = '';
    this.selectedStatus = '';

    this.cdr.detectChanges();

    console.log('Searching for:', query);

    this.showService.searchShows(query)
      .pipe(
        finalize(() => {
          if (currentRequest === this.requestId) {
            this.loading = false;

            console.log(
              'Search loading completed:',
              this.loading
            );

            this.cdr.detectChanges();
          }
        })
      )
      .subscribe({
        next: (data: { score: number; show: Show }[]) => {
          if (currentRequest !== this.requestId) return;

          this.shows = data.map(item => item.show);

          console.log('Search results:', this.shows.length);
          console.log(
            'Show names:',
            this.shows.map(show => show.name)
          );

          this.cdr.detectChanges();
        },
        error: (error) => {
          if (currentRequest !== this.requestId) return;

          console.error('Search error:', error);

          this.errorMessage = 'Search failed. Please try again.';

          this.cdr.detectChanges();
        }
      });
  }

  get filteredShows(): Show[] {
    return this.shows.filter((show: Show) => {

      const languageMatch =
        !this.selectedLanguage ||
        show.language === this.selectedLanguage;

      const genreMatch =
        !this.selectedGenre ||
        show.genres?.includes(this.selectedGenre);

      const ratingMatch =
        !this.selectedRating ||
        (
          show.rating?.average !== null &&
          show.rating?.average !== undefined &&
          show.rating.average >= Number(this.selectedRating)
        );

      const statusMatch =
        !this.selectedStatus ||
        show.status === this.selectedStatus;

      return (
        languageMatch &&
        genreMatch &&
        ratingMatch &&
        statusMatch
      );
    });
  }

  clearFilters(): void {
    this.searchText = '';
    this.selectedLanguage = '';
    this.selectedGenre = '';
    this.selectedRating = '';
    this.selectedStatus = '';

    this.loadShows();
  }
}
