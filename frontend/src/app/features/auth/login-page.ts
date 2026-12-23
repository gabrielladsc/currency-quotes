import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthApi } from '../../core/auth/auth-api';
import { SessionStore } from '../../core/auth/session-store';
import { createAuthSubmission, PASSWORD_VALIDATORS } from './auth-form';

@Component({
  selector: 'app-login-page',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login-page.html',
  styleUrl: './auth-page.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LoginPage {
  private readonly api = inject(AuthApi);
  protected readonly sessions = inject(SessionStore);
  protected readonly submission = createAuthSubmission();

  protected readonly form = inject(FormBuilder).nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', PASSWORD_VALIDATORS],
  });

  protected submit(): void {
    this.submission.submit(this.form, () => this.api.signIn(this.form.getRawValue()));
  }
}
