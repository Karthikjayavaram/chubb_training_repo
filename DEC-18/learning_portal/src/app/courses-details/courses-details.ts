import { Component, inject } from '@angular/core';
import { Course } from '../course';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';

@Component({
  imports: [CommonModule],
  selector: 'app-courses-details',
  styleUrl: './courses-details.css',
  templateUrl: './courses-details.html',
  standalone: true,
})
export class CoursesDetails {

   courses = inject(Course);
   route = inject(ActivatedRoute);  

   courseId = this.route.snapshot.paramMap.get('id');

   filteredCourse = this.courses.courses.find(course=> course.id === Number(this.courseId));
}
