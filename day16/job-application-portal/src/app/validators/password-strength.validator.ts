
import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export function passwordStrengthValidator(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const value: string = control.value || '';

    const errors = {
      minLength: value.length >= 6,
      uppercase: /[A-Z]/.test(value),
      lowercase: /[a-z]/.test(value),
      number: /[0-9]/.test(value),
      specialCharacter: /[^A-Za-z0-9]/.test(value),
      whitespace: /\s/.test(value)
    };

    const missing = Object.entries(errors)
      .filter(([key, valid]) =>
        key === 'whitespace' ? valid : !valid
      )
      .map(([key]) => key);

    return missing.length ? { passwordStrength: missing } : null;
  };
}
