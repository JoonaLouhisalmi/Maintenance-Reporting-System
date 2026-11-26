import {
  inject
} from '@angular/core';

import {
  CanActivateFn,
  Router
} from '@angular/router';

import {
  catchError,
  map,
  of
} from 'rxjs';

import {
  AuthService
} from '../services/auth';

export const adminGuard:
  CanActivateFn = () => {

  const auth =
    inject(AuthService);

  const router =
    inject(Router);

  const currentUser =
    auth.currentUser();

  if (currentUser) {
    return currentUser.role === 'ADMIN'
      ? true
      : router.createUrlTree(
          ['/maintenance']
        );
  }

  return auth
    .loadCurrentUser()
    .pipe(
      map(user =>
        user.role === 'ADMIN'
          ? true
          : router.createUrlTree(
              ['/maintenance']
            )
      ),

      catchError(() =>
        of(
          router.createUrlTree(
            ['/login']
          )
        )
      )
    );
};