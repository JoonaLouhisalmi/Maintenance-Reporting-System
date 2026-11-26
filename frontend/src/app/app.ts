import {
  Component,
  inject,
  OnInit
} from '@angular/core';

import {
  Router,
  RouterLink,
  RouterLinkActive,
  RouterOutlet
} from '@angular/router';

import {
  AuthService
} from './services/auth';

@Component({
  imports: [
    RouterLink,
    RouterLinkActive,
    RouterOutlet
  ],

  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App implements OnInit {
  readonly auth = inject(AuthService);

  private router = inject(Router);

  ngOnInit() {
    this.auth.loadCurrentUser().subscribe({
      error: () => {
        this.auth.currentUser.set(null);
      },
    });
  }

  logout() {
    this.auth.logout().subscribe({
      next: () => {
        this.router.navigate(['/']);
      },
    });
  }
}