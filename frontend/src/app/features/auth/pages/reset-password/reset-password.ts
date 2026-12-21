import { Location } from '@angular/common';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { AsyncAction } from '../../../../core/api/async-action';
import { AuthApi } from '../../../../core/auth/auth-api';
import { AuthStore } from '../../../../core/auth/auth-store';
import { fieldsMatch, PASSWORD_HINT, strongPassword } from '../../../../core/validation/password';
import { PasswordInput } from '../../../../shared/password-input/password-input';
import { takeOneTimeToken } from '../../one-time-token';

@Component({
  selector: 'app-reset-password',
  imports: [ReactiveFormsModule, RouterLink, PasswordInput],
  templateUrl: './reset-password.html',
})
export class ResetPassword implements OnInit {
  readonly tokenParam = input<string>(undefined, { alias: 'token' });

  private readonly api = inject(AuthApi);
  private readonly auth = inject(AuthStore);
  private readonly location = inject(Location);

  protected readonly action = new AsyncAction();
  protected readonly token = signal<string | null>(null);
  protected readonly passwordHint = PASSWORD_HINT;

  protected readonly form = inject(NonNullableFormBuilder).group(
    {
      newPassword: ['', strongPassword],
      confirmPassword: ['', Validators.required],
    },
    { validators: fieldsMatch('newPassword', 'confirmPassword') },
  );

  ngOnInit(): void {
    this.token.set(takeOneTimeToken(this.tokenParam(), this.location));
  }

  protected get passwordsMismatch(): boolean {
    return this.form.hasError('mismatch') && this.form.controls.confirmPassword.touched;
  }

  protected async submit(): Promise<void> {
    const token = this.token();

    if (!token || this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { newPassword } = this.form.getRawValue();
    const reset = await this.action.run(() =>
      firstValueFrom(this.api.resetPassword({ token, newPassword })),
    );

    if (reset) {
      await this.auth.signOut('password-reset');
    }
  }
}
