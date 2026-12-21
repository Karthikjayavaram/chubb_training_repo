import { Component, signal } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-temperature',
  styleUrl: './temperature.css',
  templateUrl: './temperature.html',
})
export class Temperature {
     temp = signal(24);

     increase() {
        if(this.temp() < 30){
          this.temp.set(this.temp() + 1);
        }
     }
     
     decrease() {
        if(this.temp() > 16){
          this.temp.set(this.temp() - 1);
        }
     }

     reset(){
      this.temp.set(24);
     }
}
