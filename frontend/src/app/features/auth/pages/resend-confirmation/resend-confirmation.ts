import { Component, inject, input, OnInit, signal } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { AsyncAction } from '../../../../core/api/async-action';
import { AuthApi } from '../../../../core/auth/auth-api';

@Component({
  selector: 'app-resend-confirmation',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './resend-confirmation.html',
})
export class ResendConfirmation implements OnInit {
  readonly email = input<string>();

  private readonly api = inject(AuthApi);

  protected readonly action = new AsyncAction();
  protected readonly sent = signal(false);

  protected readonly form = inject(NonNullableFormBuilder).group({
    email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
  });

  ngOnInit(): void {
    const email = this.email();
    if (email?.includes('@')) {
      this.form.patchValue({ email });
    }
  }

  protected async submit(): Promise<void> {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { email } = this.form.getRawValue();
    this.sent.set(await this.action.run(() => firstValueFrom(this.api.resendConfirmation(email))));
  }
}
