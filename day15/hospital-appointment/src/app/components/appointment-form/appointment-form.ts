import {
  Component,
  EventEmitter,
  Output,
  ViewChild,
  ElementRef
} from '@angular/core';

import { FormsModule, NgForm } from '@angular/forms';
import { Appointment } from '../../models/appointment.model';

@Component({
  selector: 'app-appointment-form',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './appointment-form.html',
  styleUrl: './appointment-form.css'
})
export class AppointmentForm {

  @Output() appointmentBooked = new EventEmitter<Appointment>();

  @ViewChild('appointmentForm') appointmentForm!: NgForm;

  @ViewChild('patientNameInput')
  patientNameInput!: ElementRef<HTMLInputElement>;

  patientName = '';

  minDate = this.getTodayDate();

  appointment: any = {
    patientName: '',
    email: '',
    phone: '',
    age: null,
    gender: '',
    department: '',
    doctorName: '',
    appointmentDate: '',
    appointmentTime: '',
    reason: '',
    terms: false
  };

  departments = [
    'General Medicine',
    'Cardiology',
    'Dermatology',
    'Orthopedics',
    'Neurology'
  ];

  doctors: { [key: string]: string[] } = {
    'General Medicine': [
      'Dr. Arun Kumar',
      'Dr. Priya Sharma'
    ],
    'Cardiology': [
      'Dr. Ravi Teja',
      'Dr. Sravani'
    ],
    'Dermatology': [
      'Dr. Meena Rao',
      'Dr. Kiran'
    ],
    'Orthopedics': [
      'Dr. Rajesh',
      'Dr. Anil Kumar'
    ],
    'Neurology': [
      'Dr. Suresh',
      'Dr. Divya'
    ]
  };

  availableDoctors: string[] = [];

  getTodayDate(): string {
    const today = new Date();
    const year = today.getFullYear();
    const month = String(today.getMonth() + 1).padStart(2, '0');
    const day = String(today.getDate()).padStart(2, '0');

    return `${year}-${month}-${day}`;
  }

  onDepartmentChange(): void {
    this.availableDoctors =
      this.doctors[this.appointment.department] || [];

    this.appointment.doctorName = '';
  }

  onSubmit(form: NgForm): void {

    if (form.invalid) {
      return;
    }

    const newAppointment: Appointment = {
      id: Date.now(),
      patientName: this.appointment.patientName,
      email: this.appointment.email,
      phone: this.appointment.phone,
      age: Number(this.appointment.age),
      gender: this.appointment.gender,
      department: this.appointment.department,
      doctorName: this.appointment.doctorName,
      appointmentDate: this.appointment.appointmentDate,
      appointmentTime: this.appointment.appointmentTime,
      reason: this.appointment.reason,
      status: 'Confirmed'
    };

    this.appointmentBooked.emit(newAppointment);

    this.resetAppointmentForm();
  }

  resetAppointmentForm(): void {

    this.appointment = {
      patientName: '',
      email: '',
      phone: '',
      age: null,
      gender: '',
      department: '',
      doctorName: '',
      appointmentDate: '',
      appointmentTime: '',
      reason: '',
      terms: false
    };

    this.availableDoctors = [];

    if (this.appointmentForm) {
      this.appointmentForm.resetForm(this.appointment);
    }
  }

  focusPatientName(): void {
    this.patientNameInput?.nativeElement.focus();
  }
}