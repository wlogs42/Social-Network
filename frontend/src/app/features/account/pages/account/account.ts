import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AsyncAction } from '../../../../core/api/async-action';
import { AuthStore } from '../../../../core/auth/auth-store';
import { fieldsMatch, PASSWORD_HINT, strongPassword } from '../../../../core/validation/password';
import { PasswordInput } from '../../../../shared/password-input/password-input';

@Component({
  selector: 'app-account',
  imports: [ReactiveFormsModule, RouterLink, DatePipe, PasswordInput],
  templateUrl: './account.html',
  styleUrl: './account.css',
})
export class Account {
  protected readonly auth = inject(AuthStore);

  protected readonly passwordAction = new AsyncAction();
  protected readonly sessionsAction = new AsyncAction();
  protected readonly passwordChanged = signal(false);
  protected readonly passwordHint = PASSWORD_HINT;

  protected readonly form = inject(NonNullableFormBuilder).group(
    {
      currentPassword: ['', [Validators.required, Validators.maxLength(64)]],
      newPassword: ['', strongPassword],
      confirmPassword: ['', Validators.required],
    },
    { validators: fieldsMatch('newPassword', 'confirmPassword') },
  );

  protected get passwordsMismatch(): boolean {
    return this.form.hasError('mismatch') && this.form.controls.confirmPassword.touched;
  }

  protected async changePassword(): Promise<void> {
    this.passwordChanged.set(false);

    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { currentPassword, newPassword } = this.form.getRawValue();

    if (
      await this.passwordAction.run(() =>
        this.auth.changePassword({ currentPassword, newPassword }),
      )
    ) {
      this.form.reset();
      this.passwordChanged.set(true);
    }
  }

  protected async logoutEverywhere(): Promise<void> {
    if (confirm('Sign out from all devices, including this one?')) {
      await this.sessionsAction.run(() => this.auth.logoutEverywhere());
    }
  }
}
