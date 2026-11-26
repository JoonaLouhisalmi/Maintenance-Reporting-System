import {
  Component,
  inject,
  OnInit,
  signal
} from '@angular/core';

import {
  DatePipe
} from '@angular/common';

import {
  FormControl,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import {
  AdminService,
  AdminUser
} from '../../services/admin';

@Component({
  selector: 'app-admin',

  imports: [
    DatePipe,
    ReactiveFormsModule
  ],

  templateUrl: './admin.html',
  styleUrl: './admin.css'
})
export class Admin
  implements OnInit {

  private readonly adminService =
    inject(AdminService);

  users =
    signal<AdminUser[]>([]);

  loading =
    signal(true);

  sending =
    signal(false);

  errorMessage =
    signal('');

  successMessage =
    signal('');

  name =
    new FormControl(
      '',
      {
        nonNullable: true,
        validators: [
          Validators.required
        ]
      }
    );

  username =
    new FormControl(
      '',
      {
        nonNullable: true,
        validators: [
          Validators.required
        ]
      }
    );

  password =
    new FormControl(
      '',
      {
        nonNullable: true,
        validators: [
          Validators.required,
          Validators.minLength(8)
        ]
      }
    );

  role =
    new FormControl(
      'MAINTENANCE',
      {
        nonNullable: true
      }
    );

  ngOnInit(): void {
    this.loadUsers();
  }

  loadUsers(): void {
    this.loading.set(true);

    this.adminService
      .getUsers()
      .subscribe({
        next: users => {
          this.users.set(users);
          this.loading.set(false);
        },

        error: error => {
          console.error(error);

          this.errorMessage.set(
            'Käyttäjien lataaminen epäonnistui.'
          );

          this.loading.set(false);
        }
      });
  }

  createUser(): void {
    this.clearMessages();

    this.name.markAsTouched();
    this.username.markAsTouched();
    this.password.markAsTouched();

    if (
      this.name.invalid ||
      this.username.invalid ||
      this.password.invalid
    ) {
      return;
    }

    this.sending.set(true);

    this.adminService
      .createUser(
        this.name.value,
        this.username.value,
        this.password.value,
        this.role.value
      )
      .subscribe({
        next: () => {
          this.successMessage.set(
            'Käyttäjä luotu.'
          );

          this.name.reset('');
          this.username.reset('');
          this.password.reset('');
          this.role.setValue(
            'MAINTENANCE'
          );

          this.sending.set(false);

          this.loadUsers();
        },

        error: error => {
          console.error(error);

          this.errorMessage.set(
            typeof error.error === 'string'
              ? error.error
              : 'Käyttäjän luominen epäonnistui.'
          );

          this.sending.set(false);
        }
      });
  }

  resetPassword(
    user: AdminUser
  ): void {

    const password =
      window.prompt(
        `Anna uusi salasana käyttäjälle ${user.name}:`
      );

    if (password === null) {
      return;
    }

    if (
      password.length < 8
    ) {
      this.errorMessage.set(
        'Salasanassa pitää olla vähintään 8 merkkiä.'
      );

      return;
    }

    this.adminService
      .resetPassword(
        user.id,
        password
      )
      .subscribe({
        next: () => {

          this.successMessage.set(
            `Käyttäjän ${user.name} salasana vaihdettu.`
          );

          this.errorMessage.set(
            ''
          );
        },

        error: error => {

          this.errorMessage.set(
            typeof error.error ===
              'string'
              ? error.error
              : 'Salasanan resetointi epäonnistui.'
          );
        }
      });
  }

  toggleActive(
    user: AdminUser
  ): void {
    this.clearMessages();

    this.adminService
      .setActive(
        user.id,
        !user.active
      )
      .subscribe({
        next: () => {
          this.loadUsers();
        },

        error: error => {
          console.error(error);

          this.errorMessage.set(
            typeof error.error === 'string'
              ? error.error
              : 'Käyttäjän tilan muuttaminen epäonnistui.'
          );
        }
      });
  }

  toggleRole(
    user: AdminUser
  ): void {
    this.clearMessages();

    const newRole =
      user.role === 'ADMIN'
        ? 'MAINTENANCE'
        : 'ADMIN';

    this.adminService
      .setRole(
        user.id,
        newRole
      )
      .subscribe({
        next: () => {
          this.loadUsers();
        },

        error: error => {
          console.error(error);

          this.errorMessage.set(
            typeof error.error === 'string'
              ? error.error
              : 'Käyttäjäroolin muuttaminen epäonnistui.'
          );
        }
      });
  }

  private clearMessages(): void {
    this.errorMessage.set('');
    this.successMessage.set('');
  }
}