import { Component, computed, inject, input, OnInit } from '@angular/core';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthStore } from '../../../../core/auth/auth-store';
import { Gender, GENDERS, Role, ROLES, UpdateUserRequest } from '../../../../core/models/user';
import { PASSWORD_HINT, strongPassword } from '../../../../core/validation/password';
import { username, USERNAME_HINT } from '../../../../core/validation/username';
import { PasswordInput } from '../../../../shared/password-input/password-input';
import { UsersStore } from '../../data-access/users-store';

@Component({
  selector: 'app-user-editor',
  imports: [ReactiveFormsModule, RouterLink, PasswordInput],
  templateUrl: './user-editor.html',
  styleUrl: './user-editor.css',
})
export class UserEditor implements OnInit {
  readonly id = input<string>();

  protected readonly store = inject(UsersStore);
  private readonly auth = inject(AuthStore);
  private readonly router = inject(Router);
  private readonly fb = inject(NonNullableFormBuilder);

  protected readonly genders = GENDERS;
  protected readonly roles = ROLES;
  protected readonly passwordHint = PASSWORD_HINT;
  protected readonly usernameHint = USERNAME_HINT;
  protected readonly today = new Date().toISOString().slice(0, 10);
  protected readonly isEdit = computed(() => !!this.id());
  protected readonly isSelf = computed(() => this.id() === this.auth.user()?.id);
  protected readonly canAdminister = computed(
    () => this.auth.isAdmin() && this.isEdit() && !this.isSelf(),
  );

  protected readonly form = this.fb.group({
    username: ['', username],
    accountName: ['', [Validators.required, Validators.maxLength(100)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
    password: ['', strongPassword],
    dateOfBirth: ['', Validators.required],
    gender: this.fb.control<Gender>('Other', Validators.required),
    isActive: true,
    role: this.fb.control<Role>('User'),
  });

  private originalEmail = '';

  async ngOnInit(): Promise<void> {
    this.store.clearError();
    const id = this.id();

    if (!id) {
      return;
    }

    if (!this.isSelf() && !this.auth.isAdmin()) {
      await this.router.navigate(['/users']);
      return;
    }

    this.form.controls.password.disable();

    const user = await this.store.loadOne(id);
    if (user) {
      this.form.patchValue(user);
      this.originalEmail = user.email;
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

    const { password, isActive, role, ...profile } = this.form.getRawValue();
    const id = this.id();

    if (!id) {
      if (await this.store.create({ ...profile, password })) {
        await this.router.navigate(['/users']);
      }
      return;
    }

    const request: UpdateUserRequest = this.canAdminister()
      ? { ...profile, isActive, role }
      : profile;
    const updated = await this.store.update(id, request);

    if (!updated) {
      return;
    }

    if (this.isSelf() && updated.email !== this.originalEmail) {
      await this.auth.signOut('email-changed');
      return;
    }

    this.auth.updateUser(updated);
    await this.router.navigate(['/users']);
  }
}
