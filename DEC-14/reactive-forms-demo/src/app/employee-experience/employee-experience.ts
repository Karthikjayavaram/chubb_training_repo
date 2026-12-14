import { Component } from '@angular/core';
import { JsonPipe } from '@angular/common';

import {
  ReactiveFormsModule,
  FormGroup,
  FormControl,
  FormArray,
  Validators
} from '@angular/forms';

@Component({
  imports: [ReactiveFormsModule, JsonPipe],
  selector: 'app-employee-experience',
  styleUrl: './employee-experience.css',
  templateUrl: './employee-experience.html',
})
export class EmployeeExperience {

       customerForm =  new FormGroup({
             empName : new FormControl('',Validators.required),
             email : new FormControl('',Validators.required),
             experience : new FormArray([
                this.createExperience()
             ])
       });


       createExperience(){
           
          return new FormGroup({
               companyName : new FormControl('',Validators.required),
               designation : new FormControl('',Validators.required),
               yearsOfExperience : new FormControl('',Validators.required),
               PreviousSalary : new FormControl('',Validators.required)
          })
       }

       get employeeExperience(){

            return this.customerForm.controls.experience ;
       }

       addExperience(){
            this.employeeExperience.push(this.createExperience());
       }

       removeExperience(index: number){
            this.employeeExperience.removeAt(index);
       }

       getTotalExperience(){
          let totalExperience = 0;

          for(let exp of this.employeeExperience.controls){
               totalExperience += Number(exp.controls.yearsOfExperience.value) ?? 0 ;
          }
          return totalExperience;
       }

       submitForm(){
          if(this.customerForm.valid){
               console.log("Total No of Companies " + this.customerForm.controls.experience.length);
               console.log("Total Experience " + this.getTotalExperience());
          }else{
               console.log('Form is invalid');
          }
       }
}
