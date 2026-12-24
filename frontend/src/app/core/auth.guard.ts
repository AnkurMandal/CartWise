import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

/** Sends visitors to the login page if the page needs an account. */
export const authGuard: CanActivateFn = () => {
  const isLoggedIn = inject(AuthService).user() !== null;
  return isLoggedIn || inject(Router).createUrlTree(['/login']);
};
