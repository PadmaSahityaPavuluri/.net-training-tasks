import {
  Component,
  Input,
  Output,
  EventEmitter
} from '@angular/core';

import { FormsModule } from '@angular/forms';

import { Appointment } from '../../models/appointment.model';

import { AppointmentCard } from '../appointment-card/appointment-card';

@Component({
  selector: 'app-appointment-list',
  standalone: true,
  imports: [
    FormsModule,
    AppointmentCard
  ],
  templateUrl: './appointment-list.html',
  styleUrl: './appointment-list.css'
})
export class AppointmentList {

  @Input() appointments: Appointment[] = [];

  @Output() cancelAppointment = new EventEmitter<number>();

  searchText = '';

  selectedDepartment = '';

  get filteredAppointments(): Appointment[] {

    return this.appointments.filter(appointment => {

      const matchesName = appointment.patientName
        .toLowerCase()
        .includes(this.searchText.toLowerCase());

      const matchesDepartment =
        this.selectedDepartment === '' ||
        appointment.department === this.selectedDepartment;

      return matchesName && matchesDepartment;

    });
  }

  onCancel(id: number): void {
    this.cancelAppointment.emit(id);
  }
}