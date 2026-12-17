import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'grade',
})
export class GradePipe implements PipeTransform {
  transform(marks : number): string {
     if(marks>=90 && marks<=100){
       return "Excellent";
     } else if(marks>=75 && marks<90){
       return "Very Good";
     } else if(marks>=60 && marks<75){
       return "Good";
     } else if(marks>=40 && marks<60){
       return "Average";
     }else if(marks>=0 && marks<40){
       return "Fail";
     }
     return "Invalid Score";
    }
  
}
