import {
  Component,
  inject,
  signal
} from '@angular/core';

import {
  FormControl,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import {
  AuthService
} from '../../services/auth';

import {
  getHttpErrorMessage
} from '../../shared/http-error-message';

@Component({
  selector: 'app-account',

  imports: [
    ReactiveFormsModule
  ],

  templateUrl:
    './account.html',

  styleUrl:
    './account.css'
})
export class Account {
  private readonly auth =
    inject(AuthService);

  currentPassword =
    new FormControl(
      '',
      {
        nonNullable: true,
        validators: [
          Validators.required
        ]
      }
    );

  newPassword =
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

  confirmPassword =
    new FormControl(
      '',
      {
        nonNullable: true,
        validators: [
          Validators.required
        ]
      }
    );

  sending =
    signal(false);

  errorMessage =
    signal('');

  successMessage =
    signal('');

  changePassword(): void {

    this.errorMessage.set('');
    this.successMessage.set('');

    this.currentPassword
      .markAsTouched();

    this.newPassword
      .markAsTouched();

    this.confirmPassword
      .markAsTouched();

    if (
      this.currentPassword.invalid ||
      this.newPassword.invalid ||
      this.confirmPassword.invalid
    ) {
      return;
    }

    if (
      this.newPassword.value !==
      this.confirmPassword.value
    ) {
      this.errorMessage.set(
        'Uudet salasanat eivät täsmää.'
      );

      return;
    }

    this.sending.set(
      true
    );

    this.auth
      .changePassword(
        this.currentPassword.value,
        this.newPassword.value
      )
      .subscribe({
        next: () => {

          this.currentPassword
            .reset('');

          this.newPassword
            .reset('');

          this.confirmPassword
            .reset('');

          this.successMessage.set(
            'Salasana vaihdettu.'
          );

          this.sending.set(
            false
          );
        },

        error: error => {

          this.errorMessage.set(
            getHttpErrorMessage(
              error,
              'Salasanan vaihtaminen epäonnistui.'
            )
          );

          this.sending.set(
            false
          );
        }
      });
  }
}