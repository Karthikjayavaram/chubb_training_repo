import { Routes } from '@angular/router';
import { Products } from './products/products';
import { ProductInfo } from './product-info/product-info';
import { Homepage } from './homepage/homepage';

export const routes: Routes = [
    {path:'', component:Homepage},
    {path:'products',component:Products},
    {path:'products/:id',component:ProductInfo}
];
