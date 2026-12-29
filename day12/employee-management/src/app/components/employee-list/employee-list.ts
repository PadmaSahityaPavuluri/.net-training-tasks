
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-employee-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './employee-list.html',
  styleUrl: './employee-list.css'
})
export class EmployeeList {

  employees = [
    { id: 1, name: 'Rahul Kumar', email: 'rahul@gmail.com', department: 'IT' },
    { id: 2, name: 'Priya Sharma', email: 'priya@gmail.com', department: 'HR' },
    { id: 3, name: 'Arjun Reddy', email: 'arjun@gmail.com', department: 'Finance' },
    { id: 4, name: 'Sneha Rao', email: 'sneha@gmail.com', department: 'Testing' },
    { id: 5, name: 'Kiran Kumar', email: 'kiran@gmail.com', department: 'Development' }
  ];

}
