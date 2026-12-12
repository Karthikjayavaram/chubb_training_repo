
import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Product } from '../product';

@Component({
  imports: [RouterLink],
  selector: 'app-search-results',
  styleUrl: './search-results.css',
  templateUrl: './search-results.html',
})
export class SearchResults {

  route = inject(ActivatedRoute);
  productService = inject(Product);

  filteredProducts = this.productService.products;

  constructor() {

    this.route.queryParamMap.subscribe(params => {

      const keyword = params.get('search') || '';

      this.filteredProducts = this.productService.searchProducts(keyword);

    });

  }

}
