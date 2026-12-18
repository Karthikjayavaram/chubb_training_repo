import { Component, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Course } from '../course';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-all',
  templateUrl: './all.html',
  styleUrl: './all.css',
  standalone: true,
  imports: [CommonModule,RouterLink]
})
export class All {

  courseService = inject(Course);
  route = inject(ActivatedRoute);

  selectedCategory = signal("all");

  filteredCourses = this.courseService.courses;

  constructor() {

    this.route.queryParamMap.subscribe(params => {

      this.selectedCategory.set(params.get('category') || 'all');
      


      if (this.selectedCategory() === 'all') {
        this.filteredCourses = this.courseService.courses;
      }
      else {
        this.filteredCourses = this.courseService.courses.filter(
          c => c.category === this.selectedCategory()
        );
      }
      

    });

  }
}