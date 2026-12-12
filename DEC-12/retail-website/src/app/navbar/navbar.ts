
import { Component, inject } from '@angular/core';
import { RouterLink, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';

@Component({
  imports: [RouterLink, FormsModule],
  selector: 'app-navbar',
  styleUrl: './navbar.css',
  templateUrl: './navbar.html',
})
export class Navbar {

  searchText = '';

  router = inject(Router);

  searchProducts() {

    if (!this.searchText.trim()) {
      return;
    }

    this.router.navigate(['/search-results'], {
      queryParams: {
        search: this.searchText.trim()
      }
    });

  }

}
