import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PolicyData } from '../policy-data';


@Component({
  imports: [RouterLink],
  selector: 'app-policies',
  styleUrl: './policies.css',
  templateUrl: './policies.html',
})
export class Policies {
    policies =  inject(PolicyData);
}
