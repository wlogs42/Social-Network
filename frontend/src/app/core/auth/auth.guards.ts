import { inject } from '@angular/core';
import { CanMatchFn, RedirectCommand, Router } from '@angular/router';
import { AuthStore } from './auth-store';

export const authGuard: CanMatchFn = (_route, segments) => {
  if (inject(AuthStore).isAuthenticated()) {
    return true;
  }

  const returnUrl = '/' + segments.map((segment) => segment.path).join('/');
  return new RedirectCommand(
    inject(Router).createUrlTree(['/auth/login'], { queryParams: { returnUrl } }),
  );
};

export const guestGuard: CanMatchFn = () =>
  inject(AuthStore).isAuthenticated() ? new RedirectCommand(inject(Router).parseUrl('/')) : true;

export const adminGuard: CanMatchFn = () =>
  inject(AuthStore).isAdmin() ? true : new RedirectCommand(inject(Router).parseUrl('/'));

export function safeReturnUrl(url: string | null | undefined): string {
  return url && url.startsWith('/') && !url.startsWith('//') && !url.startsWith('/\\') ? url : '/';
}
