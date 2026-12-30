
import { Injectable } from '@angular/core';
import { JobApplication } from '../models/application.model';

@Injectable({
  providedIn: 'root'
})
export class ApplicationService {

  private applications: JobApplication[] = [];

  addApplication(application: JobApplication): void {

    const newApplication: JobApplication = {
      ...application,

      // ID is a number, matching the model
      id: Date.now(),

      submittedAt: new Date(),

      educationalInformation: {
        ...application.educationalInformation,
        graduationYear: Number(application.educationalInformation.graduationYear),
        percentage: Number(application.educationalInformation.percentage)
      },

      professionalInformation: {
        ...application.professionalInformation,

        yearsOfExperience:
          application.professionalInformation.yearsOfExperience == null
            ? null
            : Number(application.professionalInformation.yearsOfExperience),

        expectedSalary: Number(
          application.professionalInformation.expectedSalary
        )
      },

      accountInformation: {
        ...application.accountInformation,
        password: '',
        confirmPassword: ''
      }
    };

    this.applications.push(newApplication);
  }

  getAllApplications(): JobApplication[] {
    return this.applications;
  }

  getApplicationById(id: number): JobApplication | undefined {
    return this.applications.find(app => app.id === id);
  }

  deleteApplication(id: number): void {
    this.applications = this.applications.filter(
      app => app.id !== id
    );
  }

}
