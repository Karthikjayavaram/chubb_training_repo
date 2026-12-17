// import { Component, signal } from '@angular/core';
// import { Employee } from './employee/employee';
// import { Highlight } from './highlight';
// import { FontEnlarge } from './font-enlarge';
// @Component({
//   selector: 'app-root',
//   imports: [
//     // Employee,
//     Highlight,
//     FontEnlarge,  
//   ],
//   templateUrl: './app.html',
//   styleUrl: './app.css'
// })
// export class App {

//   // showEmployee = signal(false);

//   // salary = signal(50000);

//   // showComponent() {
//   //   this.showEmployee.set(true);
//   // }

//   // hideComponent() {
//   //   this.showEmployee.set(false);
//   // }

//   // increaseSalary() {
//   //   this.salary.update(value => value + 5000);
//   // }

// }


import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { MaskPipe } from './mask-pipe';
import { GradePipe } from './grade-pipe';
import { FileSizePipe } from './file-size-pipe';
import { DiscountPipe } from './discount-pipe';
import { Card } from './card/card';


@Component({
  selector: 'app-root',
  imports: [ CommonModule, MaskPipe, GradePipe , FileSizePipe , DiscountPipe,Card],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {
  name = 'john doe';
  salary = 50000;
  joiningDate = '2024-01-15';
  performance = 0.85;
  rating = 4.5;

  employee = {
    name: this.name,
    salary: this.salary,
    joiningDate: this.joiningDate,
    performance: this.performance,
    rating: this.rating,
  };

  marks = [95, 82, 67, 50, 30 , 110 , -3 , 20];

  policyNumber = '1234567890';

  accountNumber = '9876543210';

  mobileNumber = '9876543210';

  sizes = [ 1024 , 500 , 1048576 , 2048 , 1073741824]

  prices = [1000, 2000 , 3000, 40000];
  discounts = [20, 15, 10, 5];
}