
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { finalize } from 'rxjs/operators';

import { AuthService } from '../../../core/auth/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.scss'
})
export class Login {
  email = '';
  password = '';
  showPassword = false;
  loading = false;
  errorMessage = '';

  readonly currentYear = new Date().getFullYear();

  constructor(
    private readonly auth: AuthService,
    private readonly router: Router
  ) {}

  submitLogin(): void {
    this.errorMessage = '';

    const email = this.email.trim();

    if (!email || !this.password) {
      this.errorMessage = 'Please enter your email and password.';
      return;
    }

    this.loading = true;

    this.auth.login(email, this.password)
      .pipe(finalize(() => this.loading = false))
      .subscribe({
        next: () => {
          if (this.auth.hasAdminRole()) {
            void this.router.navigate(['/admin/dashboard'], {
              replaceUrl: true
            });
            return;
          }

          this.auth.clearSession();
          this.errorMessage =
            'Your account is not authorized for the Admin Portal.';
        },
        error: error => {
          this.errorMessage =
            error?.error?.message ??
            'Unable to sign in. Please check your credentials.';
        }
      });
  }
}
