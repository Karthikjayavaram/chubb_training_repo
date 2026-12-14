import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ReactiveEmployee } from './reactive-employee/reactive-employee';
import { EmployeeSkills } from './employee-skills/employee-skills';
import { CustomerAddressManagement } from './customer-address-management/customer-address-management';
import { PurchaseOrder } from './purchase-order/purchase-order';
import { EmployeeExperience } from './employee-experience/employee-experience';
import { AccountRegistration } from './account-registration/account-registration';


@Component({
  imports: [
    RouterOutlet,
    ReactiveEmployee,
    EmployeeSkills,
    CustomerAddressManagement,
    PurchaseOrder,
    EmployeeExperience,
    AccountRegistration
  ],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('reactive-forms-demo');
}
