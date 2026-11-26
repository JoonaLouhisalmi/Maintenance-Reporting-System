import {
  inject,
  Injectable,
  signal
} from '@angular/core';

import {
  HttpClient
} from '@angular/common/http';

import {
  Observable,
  tap
} from 'rxjs';

export interface AuthUser {
  id: number;
  name: string;
  username: string;
  role: string;
}

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly http =
    inject(HttpClient);

  private readonly apiUrl =
    `/api/auth`;

  currentUser =
    signal<AuthUser | null>(
      null
    );

  setupRequired():
    Observable<{ required: boolean }> {

    return this.http.get<{
      required: boolean
    }>(
      `${this.apiUrl}/setup-required`
    );
  }

  setup(
    name: string,
    username: string,
    password: string
  ): Observable<AuthUser> {

    return this.http
      .post<AuthUser>(
        `${this.apiUrl}/setup`,
        {
          name,
          username,
          password
        }
      )
      .pipe(
        tap(user =>
          this.currentUser.set(
            user
          )
        )
      );
  }

  login(
    username: string,
    password: string
  ): Observable<AuthUser> {

    return this.http
      .post<AuthUser>(
        `${this.apiUrl}/login`,
        {
          username,
          password
        }
      )
      .pipe(
        tap(user =>
          this.currentUser.set(
            user
          )
        )
      );
  }

  loadCurrentUser():
    Observable<AuthUser> {

    return this.http
      .get<AuthUser>(
        `${this.apiUrl}/me`
      )
      .pipe(
        tap(user =>
          this.currentUser.set(
            user
          )
        )
      );
  }

  changePassword(
    currentPassword: string,
    newPassword: string
  ): Observable<void> {

    return this.http
      .post<void>(
        `${this.apiUrl}/change-password`,
        {
          currentPassword,
          newPassword
        }
      );
  }

  logout():
    Observable<void> {

    return this.http
      .post<void>(
        `${this.apiUrl}/logout`,
        {}
      )
      .pipe(
        tap(() =>
          this.currentUser.set(
            null
          )
        )
      );
  }
}