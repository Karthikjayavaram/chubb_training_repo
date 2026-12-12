import { Routes } from '@angular/router';
import { Products } from './products/products';
import { ProductInfo } from './product-info/product-info';

import { NotFound } from './not-found/not-found';

export const routes: Routes = [
    {path:'', redirectTo : 'products',pathMatch:'full'},
    {path:'products',component:Products},
    {path:'products/:id',component:ProductInfo},
    {path: '**' , component : NotFound}
];

// { path: '', redirectTo: 'products', pathMatch: 'full' },
//   { path: 'products', component: Products },
//   { path: 'product-details/:id/:name', component: ProductDetails },
//   { path: 'product-details/:id', component: ProductDetails },
//   { path: 'product-details', component: ProductDetails },
