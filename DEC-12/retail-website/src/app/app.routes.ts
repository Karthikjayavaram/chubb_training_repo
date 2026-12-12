import { Routes } from '@angular/router';
import { Homepage } from './homepage/homepage';
import { Products } from './products/products';
import { Aboutus } from './aboutus/aboutus';
import { ProductDetails } from './product-details/product-details';
import { Contactus } from './contactus/contactus';
import { SearchResults } from './search-results/search-results';

export const routes: Routes = [
    {path:'',component:Homepage},
    {path:'products',component:Products},
    {path:'about',component:Aboutus},
    {path:'contact',component:Contactus},
    {path:'products/:id',component:ProductDetails},
    {path:'search-results',component:SearchResults},
    {path:'**',redirectTo:''}
];
