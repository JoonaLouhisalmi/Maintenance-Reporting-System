import {
  inject,
  Injectable
} from '@angular/core';

import {
  HttpClient
} from '@angular/common/http';

import {
  Observable
} from 'rxjs';

export interface AdminUser {
  id: number;
  name: string;
  username: string;
  role: string;
  active: boolean;
  createdAt: string;
}

@Injectable({
  providedIn: 'root'
})
export class AdminService {
  private readonly http =
    inject(HttpClient);

  private readonly apiUrl =
    `/api/admin/users`;

  getUsers():
    Observable<AdminUser[]> {

    return this.http.get<AdminUser[]>(
      this.apiUrl
    );
  }

  createUser(
    name: string,
    username: string,
    password: string,
    role: string
  ): Observable<AdminUser> {

    return this.http.post<AdminUser>(
      this.apiUrl,
      {
        name,
        username,
        password,
        role
      }
    );
  }

  setActive(
    id: number,
    active: boolean
  ): Observable<AdminUser> {

    return this.http.patch<AdminUser>(
      `${this.apiUrl}/${id}/active`,
      {
        active
      }
    );
  }

  setRole(
    id: number,
    role: string
  ): Observable<AdminUser> {

    return this.http.patch<AdminUser>(
      `${this.apiUrl}/${id}/role`,
      {
        role
      }
    );
  }

  resetPassword(
    id: number,
    newPassword: string
  ): Observable<void> {

    return this.http.post<void>(
      `${this.apiUrl}/${id}/reset-password`,
      {
        newPassword
      }
    );
  }
}