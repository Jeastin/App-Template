import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/Authentication/auth.service';
import { isBrowser } from '../utils/browser.utils';

export const authGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  // SSR → no bloqueamos
  if (!isBrowser()) return true;

  if (!auth.getToken()) {
    router.navigate(['/login']);
    return false;
  }

  return true;
};