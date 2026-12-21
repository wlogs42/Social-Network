import { Component, computed, inject, input } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AsyncAction } from '../../../../core/api/async-action';
import { safeReturnUrl } from '../../../../core/auth/auth.guards';
import { AuthStore } from '../../../../core/auth/auth-store';
import { PasswordInput } from '../../../../shared/password-input/password-input';

const NOTICES: Record<string, string> = {
  expired: 'Your session has expired. Please sign in again.',
  'password-reset': 'Your password has been updated. You can sign in now.',
  'password-changed': 'Your password has been changed. Please sign in again.',
  'email-confirmed': 'Your email is confirmed. You can sign in now.',
  'email-changed': 'Check your new email address to confirm it, then sign in again.',
  'account-deleted': 'Your account has been deleted.',
};

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink, PasswordInput],
  templateUrl: './login.html',
})
export class Login {
  readonly returnUrl = input<string>();
  readonly reason = input<string>();

  private readonly auth = inject(AuthStore);
  private readonly router = inject(Router);

  protected readonly action = new AsyncAction();
  protected readonly notice = computed(() => NOTICES[this.reason() ?? ''] ?? null);
  protected readonly needsConfirmation = computed(
    () => this.action.status() === 403 && /confirm/i.test(this.action.error() ?? ''),
  );

  protected readonly form = inject(NonNullableFormBuilder).group({
    login: ['', [Validators.required, Validators.maxLength(256)]],
    password: ['', [Validators.required, Validators.maxLength(64)]],
  });

  protected async submit(): Promise<void> {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const signedIn = await this.action.run(() => this.auth.login(this.form.getRawValue()));

    if (signedIn) {
      await this.router.navigateByUrl(safeReturnUrl(this.returnUrl()), { replaceUrl: true });
    } else {
      this.form.controls.password.reset();
    }
  }
}
