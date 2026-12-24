import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

/** Sends visitors to the login page if the page needs an account. */
export const authGuard: CanActivateFn = () => {
  const isLoggedIn = inject(AuthService).user() !== null;
  return isLoggedIn || inject(Router).createUrlTree(['/login']);
};

/** Hides the admin page from others. The real protection is in the API, which checks the role again. */
export const adminGuard: CanActivateFn = () => {
  return inject(AuthService).isAdmin() || inject(Router).createUrlTree(['/']);
};
