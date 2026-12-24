import { Routes } from '@angular/router';
import { adminGuard, authGuard } from './core/auth.guard';
import { CompareComponent } from './features/compare/compare.component';

export const routes: Routes = [
  { path: '', component: CompareComponent, title: 'Compare prices | CartWise' },

  // Lazy loaded: the browser downloads these pages only when they are opened.
  {
    path: 'shopping-list',
    title: 'Shopping list | CartWise',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/shopping-list/shopping-list.component').then((m) => m.ShoppingListComponent),
  },
  {
    path: 'items/:id',
    title: 'Price history | CartWise',
    loadComponent: () => import('./features/item/item.component').then((m) => m.ItemComponent),
  },
  {
    path: 'alerts',
    title: 'Alerts | CartWise',
    canActivate: [authGuard],
    loadComponent: () => import('./features/alerts/alerts.component').then((m) => m.AlertsComponent),
  },
  {
    path: 'admin',
    title: 'Manage items | CartWise',
    canActivate: [adminGuard],
    loadComponent: () => import('./features/admin/admin.component').then((m) => m.AdminComponent),
  },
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
