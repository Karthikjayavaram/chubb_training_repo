import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router} from '@angular/router';
import { Product } from '../product';

@Component({
  imports: [],
  selector: 'app-product-details',
  styleUrl: './product-details.css',
  templateUrl: './product-details.html',
})
export class ProductDetails {
    activatedRouter = inject(ActivatedRoute);
    router = inject(Router);

    productId = this.activatedRouter.snapshot.paramMap.get('id');
    productService = inject(Product);

    product = this.productService.products.find( p => p.id === Number(this.productId));

}
