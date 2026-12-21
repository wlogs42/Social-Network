import { Routes } from '@angular/router';
import { guestGuard } from '../../core/auth/auth.guards';
import { ConfirmEmail } from './pages/confirm-email/confirm-email';
import { ForgotPassword } from './pages/forgot-password/forgot-password';
import { Login } from './pages/login/login';
import { Register } from './pages/register/register';
import { ResendConfirmation } from './pages/resend-confirmation/resend-confirmation';
import { ResetPassword } from './pages/reset-password/reset-password';

const authRoutes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'login' },
  { path: 'login', component: Login, canMatch: [guestGuard], title: 'Sign in' },
  { path: 'register', component: Register, canMatch: [guestGuard], title: 'Create account' },
  { path: 'forgot-password', component: ForgotPassword, title: 'Forgot password' },
  { path: 'reset-password', component: ResetPassword, title: 'Reset password' },
  { path: 'confirm-email', component: ConfirmEmail, title: 'Confirm email' },
  { path: 'resend-confirmation', component: ResendConfirmation, title: 'Resend confirmation' },
];

export default authRoutes;
