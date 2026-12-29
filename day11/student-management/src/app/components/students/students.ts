
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';

import { StudentCard } from '../student-card/student-card';
import { Student, STUDENTS } from '../../models/student';

@Component({
  selector: 'app-students',
  standalone: true,
  imports: [StudentCard, RouterLink],
  templateUrl: './students.html',
  styleUrl: './students.css'
})
export class Students implements OnInit {

  filteredStudents: Student[] = STUDENTS;

  constructor(private route: ActivatedRoute) {}

  ngOnInit(): void {
    this.route.queryParamMap.subscribe(params => {

      const department = params.get('department');

      if (department) {
        this.filteredStudents = STUDENTS.filter(
          student => student.department === department
        );
      } else {
        this.filteredStudents = STUDENTS;
      }

    });
  }
}
