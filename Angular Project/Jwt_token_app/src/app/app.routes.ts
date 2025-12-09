import { Routes } from '@angular/router';
import { Login } from './login/login';

export const routes: Routes = [

    {path:'login',component:Login},
    //{path:'dashboard',loadChildren:()=>import ('/dashboard/dahboard.module').then(m=> m/.da)}
    {path:'',redirectTo:'/login',pathMatch:'full'}
];
