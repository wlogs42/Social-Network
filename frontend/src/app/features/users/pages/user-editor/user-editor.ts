import { Component, computed, inject, input, OnInit } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { UsersStore } from '../../data-access/users-store';
import { Gender, GENDERS } from '../../models/user';

@Component({
  selector: 'app-user-editor',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './user-editor.html',
  styleUrl: './user-editor.css',
})
export class UserEditor implements OnInit {
  readonly id = input<string>();

  protected readonly store = inject(UsersStore);
  private readonly router = inject(Router);
  private readonly fb = inject(NonNullableFormBuilder);

  protected readonly genders = GENDERS;
  protected readonly today = new Date().toISOString().slice(0, 10);
  protected readonly isEdit = computed(() => !!this.id());

  protected readonly form = this.fb.group({
    username: ['', [Validators.required, Validators.maxLength(50)]],
    accountName: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
    password: ['', [Validators.minLength(8), Validators.maxLength(72)]],
    dateOfBirth: ['', Validators.required],
    gender: this.fb.control<Gender>('Other', Validators.required),
    isActive: true,
  });

  async ngOnInit(): Promise<void> {
    this.store.clearError();
    const id = this.id();

    if (!id) {
      this.form.controls.password.addValidators(Validators.required);
      this.form.controls.password.updateValueAndValidity();
      return;
    }

    const user = await this.store.loadOne(id);
    if (user) {
      this.form.patchValue(user);
    }
  }

  protected isInvalid(control: keyof typeof this.form.controls): boolean {
    const { invalid, touched } = this.form.controls[control];
    return invalid && touched;
  }

  protected async submit(): Promise<void> {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const { password, isActive, ...profile } = this.form.getRawValue();
    const id = this.id();

    const saved = id
      ? await this.store.update(id, { ...profile, isActive }, password)
      : await this.store.create({ ...profile, password });

    if (saved) {
      await this.router.navigate(['/users']);
    }
  }
}
