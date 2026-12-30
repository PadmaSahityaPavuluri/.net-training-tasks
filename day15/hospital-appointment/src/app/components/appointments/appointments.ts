import { Component, ViewChild } from '@angular/core';

import { AppointmentForm } from '../appointment-form/appointment-form';
import { AppointmentList } from '../appointment-list/appointment-list';
import { AppointmentSummary } from '../appointment-summary/appointment-summary';

import { Appointment } from '../../models/appointment.model';

@Component({
  selector: 'app-appointments',
  standalone: true,
  imports: [
    AppointmentForm,
    AppointmentList,
    AppointmentSummary
  ],
  templateUrl: './appointments.html',
  styleUrl: './appointments.css'
})
export class Appointments {

  appointments: Appointment[] = [];

  @ViewChild(AppointmentForm)
  appointmentForm!: AppointmentForm;

  onAppointmentBooked(appointment: Appointment): void {

    this.appointments = [
      ...this.appointments,
      appointment
    ];

    alert('Appointment booked successfully!');
  }

  onAppointmentCancelled(id: number): void {

    this.appointments = this.appointments.map(appointment =>
      appointment.id === id
        ? { ...appointment, status: 'Cancelled' }
        : appointment
    );

    alert('Appointment cancelled successfully!');
  }

  clearForm(): void {
    this.appointmentForm.resetAppointmentForm();
  }

  focusForm(): void {
    this.appointmentForm.focusPatientName();
  }
}