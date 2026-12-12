import { Component, inject } from '@angular/core';
import { Product } from '../product';
import { RouterLink } from '@angular/router';
@Component({
  imports: [RouterLink],
  selector: 'app-homepage',
  styleUrl: './homepage.css',
  templateUrl: './homepage.html',
})
export class Homepage {
     productService = inject(Product);

}
