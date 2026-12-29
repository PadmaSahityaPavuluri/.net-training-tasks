
import { Injectable } from '@angular/core';
import { Movie } from '../models/movie';

@Injectable({
  providedIn: 'root'
})
export class MovieService {

  private movies: Movie[] = [
    {
      id: 1,
      name: 'Pushpa 2',
      poster: 'https://placehold.co/300x400',
      language: 'Telugu',
      genre: 'Action Thriller',
      description: 'An action thriller movie.',
      releaseDate: new Date('2024-12-05'),
      duration: 200,
      ticketPrice: 300,
      discount: 20,
      rating: 8.5,
      availableSeats: 10,
      totalSeats: 10,
      status: 'Now Showing'
    },
    {
      id: 2,
      name: 'RRR',
      poster: 'https://placehold.co/300x400',
      language: 'Telugu',
      genre: 'Action Drama',
      description: 'A historical action drama.',
      releaseDate: new Date('2022-03-25'),
      duration: 187,
      ticketPrice: 250,
      discount: 10,
      rating: 9.0,
      availableSeats: 0,
      totalSeats: 20,
      status: 'Housefull'
    },
    {
      id: 3,
      name: 'Kalki 2898 AD',
      poster: 'https://placehold.co/300x400',
      language: 'Telugu',
      genre: 'Science Fiction',
      description: 'A science fiction adventure.',
      releaseDate: new Date('2024-06-27'),
      duration: 181,
      ticketPrice: 280,
      discount: 15,
      rating: 8.2,
      availableSeats: 15,
      totalSeats: 20,
      status: 'Now Showing'
    },
    {
      id: 4,
      name: 'Salaar',
      poster: 'https://placehold.co/300x400',
      language: 'Telugu',
      genre: 'Action',
      description: 'An action-packed movie.',
      releaseDate: new Date('2023-12-22'),
      duration: 175,
      ticketPrice: 220,
      discount: 5,
      rating: 7.8,
      availableSeats: 20,
      totalSeats: 20,
      status: 'Now Showing'
    },
    {
      id: 5,
      name: 'Jawan',
      poster: 'https://placehold.co/300x400',
      language: 'Hindi',
      genre: 'Action Thriller',
      description: 'A Hindi action thriller.',
      releaseDate: new Date('2023-09-07'),
      duration: 169,
      ticketPrice: 250,
      discount: 10,
      rating: 7.5,
      availableSeats: 12,
      totalSeats: 20,
      status: 'Now Showing'
    },
    {
      id: 6,
      name: 'Leo',
      poster: 'https://placehold.co/300x400',
      language: 'Tamil',
      genre: 'Action Thriller',
      description: 'A Tamil action thriller.',
      releaseDate: new Date('2023-10-19'),
      duration: 164,
      ticketPrice: 200,
      discount: 0,
      rating: 7.2,
      availableSeats: 8,
      totalSeats: 20,
      status: 'Now Showing'
    },
    {
      id: 7,
      name: 'Avengers Endgame',
      poster: 'https://placehold.co/300x400',
      language: 'English',
      genre: 'Superhero',
      description: 'A superhero action movie.',
      releaseDate: new Date('2019-04-26'),
      duration: 181,
      ticketPrice: 350,
      discount: 15,
      rating: 8.4,
      availableSeats: 0,
      totalSeats: 20,
      status: 'Housefull'
    },
    {
      id: 8,
      name: 'Devara',
      poster: 'https://placehold.co/300x400',
      language: 'Telugu',
      genre: 'Action Drama',
      description: 'An upcoming action drama.',
      releaseDate: new Date('2027-01-15'),
      duration: 180,
      ticketPrice: 300,
      discount: 10,
      rating: 8.0,
      availableSeats: 10,
      totalSeats: 20,
      status: 'Coming Soon'
    }
  ];

  getMovies(): Movie[] {
    return this.movies;
  }
}
