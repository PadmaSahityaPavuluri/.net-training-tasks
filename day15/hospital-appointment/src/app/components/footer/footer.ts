import { Component } from '@angular/core';

@Component({
  selector: 'app-footer',
  standalone: true,
  templateUrl: './footer.html',
  styleUrl: './footer.css'
})
export class Footer {
  hospitalName = 'HealthCare Plus Hospital';
  contactNumber = '+91 9876543210';
  email = 'healthcareplus@gmail.com';
}