import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';

import { Employee } from './employee/employee';
import { Department } from './department/department';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet,Employee],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  protected readonly title = signal('angular_intro');
}
