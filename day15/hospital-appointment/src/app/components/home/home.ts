import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink],
  templateUrl: './home.html',
  styleUrl: './home.css'
})
export class Home {

  hospitalName = 'HealthCare Plus Hospital';

  description = 'Providing quality healthcare with experienced doctors, modern technology and compassionate care.';

  hospitalImage = 'https://images.unsplash.com/photo-1586773860418-d37222d8fce3?w=1200';

  facilities = [
    'Experienced Doctors',
    '24/7 Emergency Services',
    'Advanced Medical Equipment',
    'Patient-Friendly Care'
  ];

}