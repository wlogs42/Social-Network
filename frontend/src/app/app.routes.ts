import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guards';
import { AuthLayout } from './layout/auth-layout/auth-layout';
import { Shell } from './layout/shell/shell';

export const routes: Routes = [
  {
    path: 'auth',
    component: AuthLayout,
    loadChildren: () => import('./features/auth/auth.routes'),
  },
  {
    path: '',
    component: Shell,
    canMatch: [authGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'users' },
      { path: 'users', loadChildren: () => import('./features/users/users.routes') },
      { path: 'account', loadChildren: () => import('./features/account/account.routes') },
    ],
  },
  { path: '**', redirectTo: '' },
];
