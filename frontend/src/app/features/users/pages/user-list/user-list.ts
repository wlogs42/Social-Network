import { DatePipe } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthStore } from '../../../../core/auth/auth-store';
import { User } from '../../../../core/models/user';
import { UsersStore } from '../../data-access/users-store';

@Component({
  selector: 'app-user-list',
  imports: [RouterLink, DatePipe],
  templateUrl: './user-list.html',
  styleUrl: './user-list.css',
})
export class UserList implements OnInit {
  protected readonly store = inject(UsersStore);
  protected readonly auth = inject(AuthStore);

  ngOnInit(): void {
    void this.store.load();
  }

  protected canManage(user: User): boolean {
    return this.auth.isAdmin() || this.auth.user()?.id === user.id;
  }

  protected async remove(user: User): Promise<void> {
    const self = this.auth.user()?.id === user.id;
    const question = self
      ? 'Delete your account? This cannot be undone.'
      : `Delete user "${user.username}"?`;

    if (confirm(question) && (await this.store.remove(user.id)) && self) {
      await this.auth.signOut('account-deleted');
    }
  }
}
