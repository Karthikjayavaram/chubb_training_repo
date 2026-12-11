import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Student } from './student/student';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet,Student],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  stuName = "Karthik"

    mathMarks = 0;
    sciMarks = 0;
    socMarks = 0;



    updateMathMarks(newMarks:number){
      this.mathMarks = newMarks;
    }

    updateSciMarks(newMarks:number){
      this.sciMarks = newMarks;
    }

    updateSocMarks(newMarks:number){
      this.socMarks = newMarks;
    }
  
}
