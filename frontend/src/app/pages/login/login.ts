import {
  Component,
  inject,
  OnInit,
  signal
} from '@angular/core';

import {
  FormControl,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';

import {
  Router
} from '@angular/router';

import {
  AuthService
} from '../../services/auth';

@Component({
  selector: 'app-login',
  imports: [
    ReactiveFormsModule
  ],
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login implements OnInit {
  private auth = inject(AuthService);
  private router = inject(Router);

  setupMode = signal(false);
  loading = signal(true);
  sending = signal(false);
  errorMessage = signal('');

  name = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required],
  });

  username = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required],
  });

  password = new FormControl('', {
    nonNullable: true,
    validators: [
      Validators.required,
      Validators.minLength(8)
    ],
  });

  ngOnInit() {
    this.auth.setupRequired().subscribe({
      next: response => {
        this.setupMode.set(
          response.required
        );

        this.loading.set(false);
      },

      error: () => {
        this.errorMessage.set(
          'Palvelimeen ei saatu yhteyttä.'
        );

        this.loading.set(false);
      },
    });
  }

  submit() {
    this.errorMessage.set('');

    this.username.markAsTouched();
    this.password.markAsTouched();

    if (this.setupMode()) {
      this.name.markAsTouched();

      if (
        this.name.invalid ||
        this.username.invalid ||
        this.password.invalid
      ) {
        return;
      }
    }
    else if (
      this.username.invalid ||
      this.password.invalid
    ) {
      return;
    }

    this.sending.set(true);

    const request = this.setupMode()
      ? this.auth.setup(
          this.name.value,
          this.username.value,
          this.password.value
        )
      : this.auth.login(
          this.username.value,
          this.password.value
        );

    request.subscribe({
      next: () => {
        this.sending.set(false);

        this.router.navigate(
          ['/maintenance']
        );
      },

      error: error => {
        console.error(error);

        this.errorMessage.set(
          this.setupMode()
            ? 'Käyttäjän luominen epäonnistui.'
            : 'Virheellinen käyttäjätunnus tai salasana.'
        );

        this.sending.set(false);
      },
    });
  }
}