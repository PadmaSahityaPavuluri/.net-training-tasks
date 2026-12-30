
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';

import { ApplicationService } from '../../services/application';
import { JobApplication } from '../../models/application.model';

@Component({
  selector: 'app-application-list',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './application-list.html',
  styleUrl: './application-list.css'
})
export class ApplicationList implements OnInit {

  applications: JobApplication[] = [];

  searchTerm = '';
  selectedRole = '';

  constructor(
    private applicationService: ApplicationService
  ) {}

  ngOnInit(): void {
    this.loadApplications();
  }

  loadApplications(): void {
    this.applications = this.applicationService.getAllApplications();
  }

  get filteredApplications(): JobApplication[] {

    return this.applications.filter(app => {

      const name = app.personalInformation.fullName.toLowerCase();

      const matchesName = name.includes(
        this.searchTerm.toLowerCase()
      );

      const matchesRole =
        !this.selectedRole ||
        app.professionalInformation.jobRole === this.selectedRole;

      return matchesName && matchesRole;
    });
  }

  get availableRoles(): string[] {

    return [
      ...new Set(
        this.applications.map(
          app => app.professionalInformation.jobRole
        )
      )
    ];
  }

  deleteApplication(id: number): void {

    this.applicationService.deleteApplication(id);

    this.loadApplications();
  }
}
