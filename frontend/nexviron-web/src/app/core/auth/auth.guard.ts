
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';
import { map } from 'rxjs/operators';

export const adminGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  const router = inject(Router);

  if (auth.isAuthenticated) {
    return true;
  }

  return auth.refreshSession().pipe(
    map(success =>
      success && auth.hasAdminRole()
        ? true
        : router.createUrlTree(['/admin/login'])
    )
  );
};
