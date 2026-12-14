import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-city-management',
  styleUrl: './city-management.css',
  templateUrl: './city-management.html',
})
export class CityManagement {
   cities = ['Hyderabad', 'Mumbai', 'Delhi', 'Pune', 'Chennai'];
    isHidden = false;
   toggle(){
     this.isHidden = !this.isHidden;
   }
   deleteCity(index: number){
     this.cities.splice(index, 1);
   }
}
