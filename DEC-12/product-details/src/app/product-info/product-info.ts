import { Component, inject  } from '@angular/core';
import { ActivatedRoute , Router } from '@angular/router';

@Component({
  imports: [],
  selector: 'app-product-info',
  styleUrl: './product-info.css',
  templateUrl: './product-info.html',
})
export class ProductInfo {
  activatedRoute = inject(ActivatedRoute);
  router = inject(Router);
  productId = this.activatedRoute.snapshot.paramMap.get('id');
  productName = this.activatedRoute.snapshot.paramMap.get('name');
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
   product = this.products.find(p => p.id === Number(this.productId));
   productNameValid = this.product && this.product.name === this.productName;
     goBack() {
    this.router.navigate(['/products']);
  }

}
