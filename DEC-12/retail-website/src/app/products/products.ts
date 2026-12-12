import { Component , inject } from '@angular/core';
import { Product} from '../product';
import { RouterLink } from '@angular/router';
@Component({
  imports: [RouterLink],
  selector: 'app-products',
  styleUrl: './products.css',
  templateUrl: './products.html',
})
export class Products {
   productService = inject(Product);
}
