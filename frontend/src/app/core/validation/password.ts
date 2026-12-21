import { AbstractControl, ValidationErrors, ValidatorFn, Validators } from '@angular/forms';

export const PASSWORD_MIN_LENGTH = 8;
export const PASSWORD_MAX_LENGTH = 64;
export const PASSWORD_HINT = `${PASSWORD_MIN_LENGTH}–${PASSWORD_MAX_LENGTH} characters with an uppercase letter, a lowercase letter and a digit.`;

const strength: ValidatorFn = ({ value }: AbstractControl<string>): ValidationErrors | null => {
  if (!value) {
    return null;
  }

  const strong =
    /[a-z]/.test(value) && /[A-Z]/.test(value) && /\d/.test(value) && value.trim() === value;
  const fitsBcrypt = new TextEncoder().encode(value).length <= 72;

  return strong && fitsBcrypt ? null : { weakPassword: true };
};

export const strongPassword: ValidatorFn[] = [
  Validators.required,
  Validators.minLength(PASSWORD_MIN_LENGTH),
  Validators.maxLength(PASSWORD_MAX_LENGTH),
  strength,
];

export function fieldsMatch(field: string, confirmation: string): ValidatorFn {
  return (group: AbstractControl): ValidationErrors | null => {
    const value = group.get(field)?.value;
    const confirmed = group.get(confirmation)?.value;
    return value && confirmed && value !== confirmed ? { mismatch: true } : null;
  };
}
