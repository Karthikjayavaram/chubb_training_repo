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
  selector: 'app-customer-address-management',
  styleUrl: './customer-address-management.css',
  templateUrl: './customer-address-management.html',
})
export class CustomerAddressManagement {
      customerForm = new FormGroup({
          name : new FormControl('',Validators.required),
          mobilenumber : new FormControl('',Validators.required),
          address: new FormArray([
              new FormControl('', Validators.required)
          ])
      })
    get address() {
    return this.customerForm.get('address') as FormArray;
  }

      addAddress(){
        if(this.address.length <=5 ){
            this.address.push(new FormControl('', Validators.required));
        }
       
         
      }

      removeAddress(index: number){
         this.address.removeAt(index);
      }
      isSubmitted = false;
      submit(){
        this.isSubmitted = true;
        if(this.customerForm.valid){
            console.log(this.customerForm.value);
        }
      }
} 
