import { inject, Injectable, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { toErrorMessage } from '../../../core/api/error-message';
import { CreateUserRequest, UpdateUserRequest, User } from '../../../core/models/user';
import { UsersApi } from './users-api';

@Injectable({ providedIn: 'root' })
export class UsersStore {
  private readonly api = inject(UsersApi);

  private readonly _users = signal<User[]>([]);
  private readonly _loading = signal(false);
  private readonly _error = signal<string | null>(null);

  readonly users = this._users.asReadonly();
  readonly loading = this._loading.asReadonly();
  readonly error = this._error.asReadonly();

  load(): Promise<boolean> {
    return this.run(async () => {
      this._users.set(await firstValueFrom(this.api.getAll()));
    });
  }

  async loadOne(id: string): Promise<User | null> {
    let user: User | null = null;
    await this.run(async () => {
      user = await firstValueFrom(this.api.getById(id));
    });
    return user;
  }

  create(request: CreateUserRequest): Promise<boolean> {
    return this.run(async () => {
      const created = await firstValueFrom(this.api.create(request));
      this._users.update((users) => [...users, created]);
    });
  }

  async update(id: string, request: UpdateUserRequest): Promise<User | null> {
    let updated: User | null = null;
    await this.run(async () => {
      const user = await firstValueFrom(this.api.update(id, request));
      this._users.update((users) =>
        users.map((existing) => (existing.id === id ? user : existing)),
      );
      updated = user;
    });
    return updated;
  }

  remove(id: string): Promise<boolean> {
    return this.run(async () => {
      await firstValueFrom(this.api.delete(id));
      this._users.update((users) => users.filter((user) => user.id !== id));
    });
  }

  clearError(): void {
    this._error.set(null);
  }

  private async run(action: () => Promise<void>): Promise<boolean> {
    this._loading.set(true);
    this._error.set(null);
    try {
      await action();
      return true;
    } catch (error) {
      this._error.set(toErrorMessage(error));
      return false;
    } finally {
      this._loading.set(false);
    }
  }
}
