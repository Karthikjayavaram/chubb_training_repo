import { Routes } from '@angular/router';
import { Courses } from './courses/courses';
import { Home } from './home/home';
import { Dashboard } from './dashboard/dashboard';
import { Login } from './login/login';
import { All } from './all/all';
import { authGuard } from './auth-guard';
import { Progress } from './progress/progress';
import { Profile } from './profile/profile';
import { CoursesDetails } from './courses-details/courses-details';


export const routes: Routes = [
    { path: '', redirectTo: '/home', pathMatch: 'full' },
    { path: 'home', component: Home},
    { path: 'courses', 
        children: [
            { path: '', component: All },
            // { path : 'development', component: Development },
            // { path : 'cloud' ,  component: Cloud },
            // {path : 'database' , component: Database }
        ],
        component: Courses  },
        {path:'courses/:id', component: CoursesDetails  },
    {path:'dashboard', 
        canActivate: [authGuard],
        children: [
            { path: '', component: Profile },
            { path: 'progress', component: Progress }
        ],
        component: Dashboard },
    {path:'login', component: Login },
    {path:'**', redirectTo: '/home' ,pathMatch: 'full'}

];
