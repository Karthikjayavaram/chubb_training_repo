import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-day-of-the-week',
  styleUrl: './day-of-the-week.css',
  templateUrl: './day-of-the-week.html',
})
export class DayOfTheWeek {
      day : number[] = [];
      toDispaly = false;
      checkDay(input:number){
        this.toDispaly = true;
          switch(input){
              case 1:
                  this.day.push(1);
                  break;
              case 2:
                  this.day.push(2);
                  break;
              case 3:
                  this.day.push(3);
                  break;
              case 4:
                  this.day.push(4);
                  break;
              case 5:
                  this.day.push(5);
                  break;
              case 6:
                  this.day.push(6);
                  break;
              case 7:
                  this.day.push(7);
                  break;
              default:
                  this.day.push(0);
          }
      }
}
