
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { MovieService } from '../../services/movie';
import { Movie } from '../../models/movie';
import { MovieCard } from '../movie-card/movie-card';

@Component({
  selector: 'app-movies',
  standalone: true,
  imports: [CommonModule, FormsModule, MovieCard],
  templateUrl: './movies.html',
  styleUrl: './movies.css'
})
export class Movies {

  movies: Movie[] = [];
  filteredMovies: Movie[] = [];

  selectedMovie: Movie | undefined;

  selectedLanguage = 'All';
  selectedStatus = 'All';

  languages: string[] = [];

  showTimings: string[] = [
    '10:00 AM',
    '1:00 PM',
    '4:00 PM',
    '7:00 PM',
    '10:00 PM'
  ];

  selectedShowTime = '7:00 PM';

  constructor(private movieService: MovieService) {
    this.movies = this.movieService.getMovies();
    this.filteredMovies = this.movies;
    this.selectedMovie = this.movies[0];

    this.languages = [
      ...new Set(this.movies.map(movie => movie.language))
    ];
  }

  filterMovies(): void {
    this.filteredMovies = this.movies.filter(movie => {

      const languageMatch =
        this.selectedLanguage === 'All' ||
        movie.language === this.selectedLanguage;

      const statusMatch =
        this.selectedStatus === 'All' ||
        movie.status === this.selectedStatus;

      return languageMatch && statusMatch;
    });
  }

  bookTicket(movie: Movie): void {
    if (movie.availableSeats > 0 && movie.status === 'Now Showing') {

      movie.availableSeats--;

      if (movie.availableSeats === 0) {
        movie.status = 'Housefull';
      }

      this.filterMovies();

      alert(
        `Ticket booked successfully!\n\n` +
        `Movie: ${movie.name}\n` +
        `Show Time: ${this.selectedShowTime}\n` +
        `Remaining Seats: ${movie.availableSeats}\n` +
        `Status: ${movie.status}`
      );
    }
  }
}
