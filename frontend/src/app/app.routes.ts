import { Routes } from '@angular/router';
import { CompareComponent } from './features/compare/compare.component';

export const routes: Routes = [
  { path: '', component: CompareComponent, title: 'Compare prices | CartWise' },

  // Lazy loaded: the browser downloads these pages only when they are opened.
  {
    path: 'login',
    title: 'Log in | CartWise',
    loadComponent: () => import('./features/auth/login.component').then((m) => m.LoginComponent),
  },
  {
    path: 'register',
    title: 'Create account | CartWise',
    loadComponent: () => import('./features/auth/register.component').then((m) => m.RegisterComponent),
  },

  { path: '**', redirectTo: '' },
];
