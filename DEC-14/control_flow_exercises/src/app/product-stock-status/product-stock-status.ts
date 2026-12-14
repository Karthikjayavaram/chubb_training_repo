import { Component } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-product-stock-status',
  styleUrl: './product-stock-status.css',
  templateUrl: './product-stock-status.html',
})
export class ProductStockStatus {
      canPurchase = true;
      checkStatus(stock:number){
        if(stock <= 0){
          this.canPurchase = false;
        } else {
          this.canPurchase = true;
        }
        return this.canPurchase;
      }
     products = [
{ id: 101, name: 'Laptop', stock: 10 },
{ id: 102, name: 'Mouse', stock: 0 },
{ id: 103, name: 'Keyboard', stock: 3 },
{ id: 104, name: 'Monitor', stock: 15 }
];
}
