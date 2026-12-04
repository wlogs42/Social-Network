import { DatePipe } from '@angular/common';
import { Component, inject, OnInit } from '@angular/core';
import { RouterLink } from '@angular/router';
import { UsersStore } from '../../data-access/users-store';
import { User } from '../../models/user';

@Component({
  selector: 'app-user-list',
  imports: [RouterLink, DatePipe],
  templateUrl: './user-list.html',
  styleUrl: './user-list.css',
})
export class UserList implements OnInit {
  protected readonly store = inject(UsersStore);

  ngOnInit(): void {
    void this.store.load();
  }

  protected async remove(user: User): Promise<void> {
    if (confirm(`Delete user "${user.username}"?`)) {
      await this.store.remove(user.id);
    }
  }
}
