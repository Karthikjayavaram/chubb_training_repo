import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { StudentGrades } from './student-grades/student-grades';
import { ProductStockStatus } from './product-stock-status/product-stock-status';
import { DayOfTheWeek } from './day-of-the-week/day-of-the-week';
import { CityManagement } from './city-management/city-management';

@Component({
  imports: [RouterOutlet,StudentGrades,ProductStockStatus,DayOfTheWeek,CityManagement],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('control_flow_exercises');
}
