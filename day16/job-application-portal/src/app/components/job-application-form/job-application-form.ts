
import { Component, OnInit } from '@angular/core';

import {
  FormBuilder,
  FormGroup,
  FormArray,
  Validators,
  AbstractControl,
  ValidationErrors,
  ValidatorFn,
  ReactiveFormsModule
} from '@angular/forms';

import { nameValidator } from '../../validators/name.validator';
import { emailDomainValidator } from '../../validators/email-domain.validator';
import { passwordStrengthValidator } from '../../validators/password-strength.validator';
import { passwordMatchValidator } from '../../validators/password-match.validator';
import { minimumAgeValidator } from '../../validators/age.validator';
import { usernameValidator } from '../../validators/username.validator';

import { ApplicationService } from '../../services/application';

@Component({
  selector: 'app-job-application-form',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './job-application-form.html',
  styleUrl: './job-application-form.css'
})
export class JobApplicationForm implements OnInit {

  applicationForm!: FormGroup;
  submitted = false;
  successMessage = '';

  constructor(
    private fb: FormBuilder,
    private applicationService: ApplicationService
  ) {}

  ngOnInit(): void {

    this.applicationForm = this.fb.group({

      personalInformation: this.fb.group({
        fullName: ['', [
          Validators.required,
          Validators.minLength(3),
          nameValidator()
        ]],

        email: ['', [
          Validators.required,
          Validators.email,
          emailDomainValidator([
            'gmail.com',
            'outlook.com',
            'yahoo.com'
          ])
        ]],

        phoneNumber: ['', [
          Validators.required,
          Validators.pattern(/^[0-9]{10}$/),
          Validators.minLength(10),
          Validators.maxLength(10)
        ]],

        dateOfBirth: ['', [
          Validators.required,
          minimumAgeValidator(18)
        ]],

        gender: ['', Validators.required],

        address: ['', [
          Validators.required,
          Validators.minLength(10)
        ]],

        city: ['', Validators.required],

        pinCode: ['', [
          Validators.required,
          Validators.pattern(/^[0-9]{6}$/)
        ]]
      }),

      educationalInformation: this.fb.group({
        qualification: ['', Validators.required],
        specialization: ['', Validators.required],
        collegeName: ['', Validators.required],

        graduationYear: ['', [
          Validators.required,
          Validators.min(1900),
          Validators.max(new Date().getFullYear())
        ]],

        percentage: ['', [
          Validators.required,
          Validators.min(0),
          Validators.max(100)
        ]]
      }),

      professionalInformation: this.fb.group({
        jobRole: ['', Validators.required],
        experienceType: ['Fresher', Validators.required],
        yearsOfExperience: [''],
        previousCompany: [''],

        expectedSalary: ['', [
          Validators.required,
          Validators.min(15000)
        ]],

        preferredLocation: ['', Validators.required],
        noticePeriod: ['']
      }),

      accountInformation: this.fb.group({

        username: ['', [
          Validators.required,
          Validators.minLength(5),
          usernameValidator()
        ]],

        password: ['', [
          Validators.required,
          passwordStrengthValidator()
        ]],

        confirmPassword: ['', Validators.required],

        termsAndConditions: [
          false,
          Validators.requiredTrue
        ]

      }, {
        validators: [passwordMatchValidator()]
      }),

      skills: this.fb.array(
        [this.createSkill()],
        { validators: [this.uniqueSkillValidator()] }
      ),

      projects: this.fb.array([])

    });

    this.applicationForm
      .get('professionalInformation.experienceType')
      ?.valueChanges.subscribe(value => {
        this.updateExperienceValidators(value);
      });

    this.updateExperienceValidators('Fresher');
  }

  // FormArray getters

  get skills(): FormArray {
    return this.applicationForm.get('skills') as FormArray;
  }

  get projects(): FormArray {
    return this.applicationForm.get('projects') as FormArray;
  }

  // Skills

  createSkill(): FormGroup {
    return this.fb.group({
      skillName: ['', Validators.required],
      proficiencyLevel: ['', Validators.required]
    });
  }

  addSkill(): void {
    if (this.skills.length < 10) {
      this.skills.push(this.createSkill());
    }
  }

  removeSkill(index: number): void {
    if (this.skills.length > 1) {
      this.skills.removeAt(index);
    }
  }

  // Duplicate skill validator

  uniqueSkillValidator(): ValidatorFn {
    return (control: AbstractControl): ValidationErrors | null => {

      const skills = control.value as Array<{ skillName: string }>;

      if (!skills) {
        return null;
      }

      const names = skills
        .map(skill => skill.skillName?.trim().toLowerCase())
        .filter(name => !!name);

      return new Set(names).size === names.length
        ? null
        : { duplicateSkills: true };
    };
  }

  // Projects

  createProject(): FormGroup {
    return this.fb.group({

      projectTitle: ['', Validators.required],

      technologiesUsed: ['', Validators.required],

      projectDescription: ['', [
        Validators.required,
        Validators.minLength(20)
      ]],

      githubUrl: ['', Validators.pattern(
        /^https?:\/\/(www\.)?github\.com\/[A-Za-z0-9_.-]+\/[A-Za-z0-9_.-]+\/?$/
      )]

    });
  }

  addProject(): void {
    this.projects.push(this.createProject());
  }

  removeProject(index: number): void {
    this.projects.removeAt(index);
  }

  // Conditional experience validators

  updateExperienceValidators(type: string): void {

    const professional = this.applicationForm
      .get('professionalInformation') as FormGroup;

    const years = professional.get('yearsOfExperience');
    const company = professional.get('previousCompany');
    const notice = professional.get('noticePeriod');

    if (type === 'Experienced') {

      years?.setValidators([
        Validators.required,
        Validators.min(0.01)
      ]);

      company?.setValidators(Validators.required);
      notice?.setValidators(Validators.required);

    } else {

      years?.clearValidators();
      company?.clearValidators();
      notice?.clearValidators();

      years?.reset();
      company?.reset();
      notice?.reset();
    }

    years?.updateValueAndValidity();
    company?.updateValueAndValidity();
    notice?.updateValueAndValidity();
  }

  // Demonstrate patchValue()

  loadSampleData(): void {

    this.applicationForm.patchValue({

      personalInformation: {
        fullName: 'Rahul Kumar',
        email: 'rahul@gmail.com',
        phoneNumber: '9876543210',
        gender: 'Male',
        city: 'Hyderabad'
      },

      educationalInformation: {
        qualification: 'B.Tech',
        specialization: 'Computer Science'
      }

    });

  }

  // Demonstrate setValue()

  setPersonalInformation(): void {

    this.applicationForm
      .get('personalInformation')
      ?.setValue({

        fullName: 'Rahul Kumar',
        email: 'rahul@gmail.com',
        phoneNumber: '9876543210',
        dateOfBirth: '2000-05-15',
        gender: 'Male',
        address: 'Hyderabad, Telangana',
        city: 'Hyderabad',
        pinCode: '500001'

      });

  }

  // Submit application

  submitApplication(): void {

    this.submitted = true;

    if (this.applicationForm.invalid) {

      this.applicationForm.markAllAsTouched();
      this.successMessage = '';

      return;
    }

    const applicationData = this.applicationForm.getRawValue();

    // Save application through service
    this.applicationService.addApplication(applicationData);

    console.log('Application Submitted:', applicationData);

    // Reset form first
    this.resetForm();

    // Display success message after reset
    this.successMessage =
      'Congratulations! Your job application has been submitted successfully.';

  }

  // Reset form

  resetForm(): void {

    this.applicationForm.reset();

    this.skills.clear();
    this.skills.push(this.createSkill());

    this.projects.clear();

    this.applicationForm
      .get('professionalInformation.experienceType')
      ?.setValue('Fresher');

    this.successMessage = '';
    this.submitted = false;
  }

}
