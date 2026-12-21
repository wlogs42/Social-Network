import { HttpErrorResponse } from '@angular/common/http';
import { signal } from '@angular/core';
import { toErrorMessage } from './error-message';

export class AsyncAction {
  private readonly _pending = signal(false);
  private readonly _error = signal<string | null>(null);
  private readonly _status = signal<number | null>(null);

  readonly pending = this._pending.asReadonly();
  readonly error = this._error.asReadonly();
  readonly status = this._status.asReadonly();

  async run(action: () => Promise<unknown>): Promise<boolean> {
    if (this._pending()) {
      return false;
    }

    this._pending.set(true);
    this.reset();

    try {
      await action();
      return true;
    } catch (error) {
      this._error.set(toErrorMessage(error));
      this._status.set(error instanceof HttpErrorResponse ? error.status : null);
      return false;
    } finally {
      this._pending.set(false);
    }
  }

  reset(): void {
    this._error.set(null);
    this._status.set(null);
  }
}
