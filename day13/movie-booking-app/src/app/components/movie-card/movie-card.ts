
import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

import { Movie } from '../../models/movie';
import { MovieHighlight } from '../../directives/movie-highlight';
import { TrendingMovie } from '../../directives/trending-movie';

import { DiscountPipe } from '../../pipes/discount-pipe';
import { MovieDurationPipe } from '../../pipes/movie-duration-pipe';

@Component({
  selector: 'app-movie-card',
  standalone: true,
  imports: [
    CommonModule,
    MovieHighlight,
    TrendingMovie,
    DiscountPipe,
    MovieDurationPipe
  ],
  templateUrl: './movie-card.html',
  styleUrl: './movie-card.css'
})
export class MovieCard {

  @Input() movie!: Movie;

  @Output() book = new EventEmitter<Movie>();

  bookMovie(): void {
    this.book.emit(this.movie);
  }

  get seatPercentage(): number {
    if (!this.movie || this.movie.totalSeats === 0) {
      return 0;
    }

    return (this.movie.availableSeats / this.movie.totalSeats) * 100;
  }
}
