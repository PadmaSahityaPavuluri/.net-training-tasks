
export interface PersonalInformation {
  fullName: string;
  email: string;
  phoneNumber: string;
  dateOfBirth: string;
  gender: string;
  address: string;
  city: string;
  pinCode: string;
}

export interface EducationalInformation {
  qualification: string;
  specialization: string;
  collegeName: string;
  graduationYear: number;
  percentage: number;
}

export interface ProfessionalInformation {
  jobRole: string;
  experienceType: string;
  yearsOfExperience: number | null;
  previousCompany: string;
  expectedSalary: number;
  preferredLocation: string;
  noticePeriod: string;
}

export interface AccountInformation {
  username: string;
  password: string;
  confirmPassword: string;
  termsAndConditions: boolean;
}

export interface Skill {
  skillName: string;
  proficiencyLevel: string;
}

export interface Project {
  projectTitle: string;
  technologiesUsed: string;
  projectDescription: string;
  githubUrl: string;
}

export interface JobApplication {
  id: number;
  personalInformation: PersonalInformation;
  educationalInformation: EducationalInformation;
  professionalInformation: ProfessionalInformation;
  accountInformation: AccountInformation;
  skills: Skill[];
  projects: Project[];
  submittedAt?: Date;
}
