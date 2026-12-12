import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [FormsModule],
  selector: 'app-contactus',
  styleUrl: './contactus.css',
  templateUrl: './contactus.html',
})
export class Contactus {

  submitted = false;

  contact = {
    name: '',
    email: '',
    phone: '',
    subject: '',
    message: ''
  };

  submitForm() {
    console.log('Contact Form Details:', this.contact);
    this.submitted = true;
  }

}