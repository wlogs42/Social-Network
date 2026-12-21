import { Component, inject, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AsyncAction } from '../../../../core/api/async-action';
import { AuthStore } from '../../../../core/auth/auth-store';
import { Gender, GENDERS } from '../../../../core/models/user';
import { fieldsMatch, PASSWORD_HINT, strongPassword } from '../../../../core/validation/password';
import { username, USERNAME_HINT } from '../../../../core/validation/username';
import { PasswordInput } from '../../../../shared/password-input/password-input';

@Component({
  selector: 'app-register',
  imports: [ReactiveFormsModule, RouterLink, PasswordInput],
  templateUrl: './register.html',
})
export class Register {
  private readonly auth = inject(AuthStore);
  private readonly fb = inject(NonNullableFormBuilder);

  protected readonly action = new AsyncAction();
  protected readonly registeredEmail = signal<string | null>(null);
  protected readonly genders = GENDERS;
  protected readonly passwordHint = PASSWORD_HINT;
  protected readonly usernameHint = USERNAME_HINT;
  protected readonly today = new Date().toISOString().slice(0, 10);

  protected readonly form = this.fb.group(
    {
      username: ['', username],
      accountName: ['', [Validators.required, Validators.maxLength(100)]],
      email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
      password: ['', strongPassword],
      confirmPassword: ['', Validators.required],
      dateOfBirth: ['', Validators.required],
      gender: this.fb.control<Gender>('Other', Validators.required),
    },
    { validators: fieldsMatch('password', 'confirmPassword') },
  );

  protected isInvalid(control: keyof typeof this.form.controls): boolean {
    const { invalid, touched } = this.form.controls[control];
    return invalid && touched;
  }

  protected get passwordsMismatch(): boolean {
    return this.form.hasError('mismatch') && this.form.controls.confirmPassword.touched;
  }

  protected async submit(): Promise<void> {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { confirmPassword, ...request } = this.form.getRawValue();

    if (await this.action.run(() => this.auth.register(request))) {
      this.registeredEmail.set(request.email);
      this.form.reset();
    }
  }
}
