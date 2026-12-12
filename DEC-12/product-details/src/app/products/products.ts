import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

@Component({
  imports: [RouterLink],
  selector: 'app-products',
  styleUrl: './products.css',
  templateUrl: './products.html',
})
export class Products {
  

  products = [
    {
      id: 1,
      name: 'Laptop',
      price: 55000,
      category: 'Electronics',
      description: 'High-performance laptop'
    },
    {
      id: 2,
      name: 'Mobile',
      price: 25000,
      category: 'Electronics',
      description: 'Latest smartphone'
    },
    {
      id: 3,
      name: 'Headphones',
      price: 3000,
      category: 'Accessories',
      description: 'Wireless headphones'
    }
  ];

}