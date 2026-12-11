import { Component, inject } from '@angular/core';
import { Calculator } from '../calculator';

@Component({
  selector: 'app-calculator',
  styleUrl: './calculator.css',
  templateUrl: './calculator.html',
})
export class CalculatorComponent {

  result = 0;
  calculatorService = inject(Calculator);

  addition(){
    this.result = this.calculatorService.add(5, 3); // Example usage with fixed numbers
  }
  subtraction(){
    this.result = this.calculatorService.sub(5, 3); // Example usage with fixed numbers
  }
  multiplication(){
    this.result = this.calculatorService.mul(5, 3); // Example usage with fixed numbers
  }
  division(){
    this.result = this.calculatorService.div(6, 3); // Example usage with fixed numbers
  }

}
