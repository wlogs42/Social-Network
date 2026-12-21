import { Location } from '@angular/common';
import { Component, inject, input, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { AsyncAction } from '../../../../core/api/async-action';
import { AuthApi } from '../../../../core/auth/auth-api';
import { takeOneTimeToken } from '../../one-time-token';

@Component({
  selector: 'app-confirm-email',
  imports: [RouterLink],
  templateUrl: './confirm-email.html',
})
export class ConfirmEmail implements OnInit {
  readonly tokenParam = input<string>(undefined, { alias: 'token' });

  private readonly api = inject(AuthApi);
  private readonly router = inject(Router);
  private readonly location = inject(Location);

  protected readonly action = new AsyncAction();
  protected readonly confirmed = signal(false);

  async ngOnInit(): Promise<void> {
    const token = takeOneTimeToken(this.tokenParam(), this.location);

    if (!token) {
      await this.router.navigate(['/auth/resend-confirmation']);
      return;
    }

    this.confirmed.set(await this.action.run(() => firstValueFrom(this.api.confirmEmail(token))));
  }
}
