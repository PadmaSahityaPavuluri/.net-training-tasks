
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Auth } from '../../services/auth';

@Component({
  selector: 'app-employee-dashboard',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './employee-dashboard.html',
  styleUrl: './employee-dashboard.css'
})
export class EmployeeDashboard {

  employee: any;

  tasks = [
    { id: 1, title: 'Complete Angular Assignment', status: 'Completed' },
    { id: 2, title: 'Learn Bootstrap Styling', status: 'In Progress' },
    { id: 3, title: 'Practice TypeScript', status: 'Pending' },
    { id: 4, title: 'Create Employee Dashboard', status: 'In Progress' },
    { id: 5, title: 'Submit Project', status: 'Pending' }
  ];

  constructor(private auth: Auth) {
    this.employee = this.auth.getUser();
  }

}
