import { Validators } from '@angular/forms';

export const USERNAME_HINT = '3–50 characters: letters, digits, dots and underscores.';

export const username = [
  Validators.required,
  Validators.minLength(3),
  Validators.maxLength(50),
  Validators.pattern(/^[A-Za-z0-9](?:[A-Za-z0-9._]*[A-Za-z0-9])?$/),
];
