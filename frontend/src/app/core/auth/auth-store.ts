import { computed, DestroyRef, inject, Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { User } from '../models/user';
import { AuthApi } from './auth-api';
import { AuthResponse, ChangePasswordRequest, LoginRequest, RegisterRequest } from './auth.models';

type AuthEvent = 'signed-in' | 'signed-out';

@Injectable({ providedIn: 'root' })
export class AuthStore {
  private readonly api = inject(AuthApi);
  private readonly router = inject(Router);
  private readonly channel =
    typeof BroadcastChannel === 'undefined' ? null : new BroadcastChannel('auth');

  private readonly _user = signal<User | null>(null);
  private accessToken: string | null = null;
  private refreshing: Promise<boolean> | null = null;

  readonly user = this._user.asReadonly();
  readonly isAuthenticated = computed(() => this._user() !== null);
  readonly isAdmin = computed(() => this._user()?.role === 'Admin');

  constructor() {
    if (this.channel) {
      this.channel.onmessage = ({ data }: MessageEvent<AuthEvent>) => this.onRemoteEvent(data);
      inject(DestroyRef).onDestroy(() => this.channel?.close());
    }
  }

  get token(): string | null {
    return this.accessToken;
  }

  async restore(): Promise<void> {
    await this.refresh();
  }

  async login(request: LoginRequest): Promise<void> {
    this.start(await firstValueFrom(this.api.login(request)));
    this.broadcast('signed-in');
  }

  async register(request: RegisterRequest): Promise<void> {
    await firstValueFrom(this.api.register(request));
  }

  refresh(): Promise<boolean> {
    this.refreshing ??= firstValueFrom(this.api.refresh())
      .then((response) => {
        this.start(response);
        return true;
      })
      .catch(() => {
        this.clear();
        return false;
      })
      .finally(() => (this.refreshing = null));

    return this.refreshing;
  }

  async logout(): Promise<void> {
    await firstValueFrom(this.api.logout()).catch(() => undefined);
    await this.signOut();
  }

  async logoutEverywhere(): Promise<void> {
    await firstValueFrom(this.api.logoutEverywhere());
    await this.signOut();
  }

  async changePassword(request: ChangePasswordRequest): Promise<void> {
    this.start(await firstValueFrom(this.api.changePassword(request)));
  }

  updateUser(user: User): void {
    if (this._user()?.id === user.id) {
      this._user.set(user);
    }
  }

  async signOut(reason?: string): Promise<void> {
    this.clear();
    this.broadcast('signed-out');
    await this.router.navigate(['/auth/login'], { queryParams: reason ? { reason } : {} });
  }

  private start(response: AuthResponse): void {
    this.accessToken = response.accessToken;
    this._user.set(response.user);
  }

  private clear(): void {
    this.accessToken = null;
    this._user.set(null);
  }

  private broadcast(event: AuthEvent): void {
    this.channel?.postMessage(event);
  }

  private async onRemoteEvent(event: AuthEvent): Promise<void> {
    if (event === 'signed-out' && this.isAuthenticated()) {
      this.clear();
      await this.router.navigate(['/auth/login']);
    }

    if (event === 'signed-in' && !this.isAuthenticated() && (await this.refresh())) {
      await this.router.navigateByUrl('/');
    }
  }
}
