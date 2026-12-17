import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Policies } from './policies/policies';


import { PoliciesWebsite } from './policies-website/policies-website';
import { NotFound } from './not-found/not-found';
import { About } from './about/about';

export const routes: Routes = [
     {path :'', component: Home},
     {path : '/policies', component: Policies},
     {path : '/policies/:id',component:PoliciesWebsite},
     {path : '/about' , component: About},
     {path : '**', component: NotFound}
];
