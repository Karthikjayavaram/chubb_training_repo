import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-employee',
  imports: [FormsModule],
  templateUrl: './employee.html',
  styleUrl: './employee.css',
})
export class Employee {

  // one way binding = interpolation
  // two way binding = ngModel

  salary = 50000 ;

  increment(){
     this.salary = this.salary + 1.1 * this.salary ; 
  }

  decrement(){
    this.salary = this.salary - 1.1 * this.salary ; 
  }

  reset(){
    this.salary = 50000;
  }

  employeeName ='Karthik Jayavaram';
  
}
