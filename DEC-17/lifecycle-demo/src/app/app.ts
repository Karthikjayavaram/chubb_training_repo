import { Component, signal } from '@angular/core';
import { Employee } from './employee/employee';
import { Highlight } from './highlight';
import { FontEnlarge } from './font-enlarge';
@Component({
  selector: 'app-root',
  imports: [
    // Employee,
    Highlight,
    FontEnlarge,  
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  // showEmployee = signal(false);

  // salary = signal(50000);

  // showComponent() {
  //   this.showEmployee.set(true);
  // }

  // hideComponent() {
  //   this.showEmployee.set(false);
  // }

  // increaseSalary() {
  //   this.salary.update(value => value + 5000);
  // }

}