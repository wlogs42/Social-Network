import { Component, input, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';

@Component({
  selector: 'app-password-input',
  imports: [ReactiveFormsModule],
  template: `
    <span class="password-field">
      <input
        [type]="visible() ? 'text' : 'password'"
        [formControl]="control()"
        [attr.autocomplete]="autocomplete()"
        [attr.maxlength]="64"
        spellcheck="false"
        autocapitalize="off"
      />
      <button class="password-toggle" type="button" (click)="visible.set(!visible())">
        {{ visible() ? 'Hide' : 'Show' }}
      </button>
    </span>
  `,
})
export class PasswordInput {
  readonly control = input.required<FormControl<string>>();
  readonly autocomplete = input<'current-password' | 'new-password'>('current-password');

  protected readonly visible = signal(false);
}
