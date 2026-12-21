import { Component, inject, signal } from '@angular/core';
import { Discount } from '../discount';

@Component({
  imports: [],
  selector: 'app-product',
  styleUrl: './product.css',
  templateUrl: './product.html',
})
export class Product {
   discountService = inject(Discount);

   price  = signal(2000)      ;

   calculateFinalPrice(){
    const discountPercentage = this.discountService.getDiscountPercentage();
    this.price.set(this.price() - (this.price() * discountPercentage / 100));
    return this.price()   ;
   }
   
}
