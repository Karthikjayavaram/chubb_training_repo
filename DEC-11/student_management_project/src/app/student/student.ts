import { Component , input , output } from '@angular/core';

@Component({
  selector: 'app-student',
  imports: [],
  templateUrl: './student.html',
  styleUrl: './student.css',
})
export class Student {

    mathMarks = input<number>(0);
    sciMarks = input<number>(0);
    socMarks = input<number>(0);

    sciMarksChanged = output<number>();
    socMarksChanged = output<number>();
    mathMarksChanged = output<number>();

    increaseMathMarks(){
      let newMarks = this.mathMarks() + 5;

      this.mathMarksChanged.emit(newMarks);
    }

    decreaseMathMarks(){
       let newMarks = this.mathMarks() - 5 ;
       this.mathMarksChanged.emit(newMarks);
    }

    increaseScienceMarks(){
      let newMarks = this.sciMarks() + 5;

      this.sciMarksChanged.emit(newMarks);
    }

    decreaseScienceMarks(){
       let newMarks = this.sciMarks() - 5 ;
       this.sciMarksChanged.emit(newMarks);
    }
    
    increaseSocialMarks(){
      let newMarks = this.socMarks() + 5;

      this.socMarksChanged.emit(newMarks);
    }

    decreaseSocialMarks(){
       let newMarks = this.socMarks() - 5 ;
       this.socMarksChanged.emit(newMarks);
    }

    resetMarks(){
       let newMarks = 0;
       this.mathMarksChanged.emit(newMarks);
       this.sciMarksChanged.emit(newMarks);
       this.socMarksChanged.emit(newMarks);
    }
}
