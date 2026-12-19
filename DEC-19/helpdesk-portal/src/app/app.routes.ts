import { Routes } from '@angular/router';
import { Home } from './home/home';
import { Dashboard } from './dashboard/dashboard';
import { Login } from './login/login';
import { Admin } from './admin/admin';
import { Tickets } from './tickets/tickets';
import { Summary } from './summary/summary';
import { Viewdetails } from './viewdetails/viewdetails';
import { authGuard } from './auth-guard';
import { ticketResolver } from './ticket-resolver';

export const routes: Routes = [
    {
        path: '',component: Home 
    },
    {
        path: 'dashboard',
        canActivate: [authGuard],
         component: Dashboard,
        children: [
      { path: '', redirectTo: 'tickets', pathMatch: 'full' },
      { path: 'tickets', component: Tickets,
        resolve: {
          ticketData: ticketResolver
        }
       },
      { path: 'tickets/:id', loadComponent() {
            return import('./viewdetails/viewdetails').then(m => m.Viewdetails);
        }},
      { path: 'summary', loadComponent() {
            return import('./summary/summary').then(m => m.Summary);
        }    }
    ]
       
    },
    {
        path : 'admin',
        canActivate: [authGuard],
        loadComponent() {
            return import('./admin/admin').then(m => m.Admin);
        },
       
    },
    {
        path:'login',
        component: Login
    }
];
