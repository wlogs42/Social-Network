import { Routes } from '@angular/router';
import { UserEditor } from './pages/user-editor/user-editor';
import { UserList } from './pages/user-list/user-list';

const usersRoutes: Routes = [
  { path: '', component: UserList, title: 'Users' },
  { path: 'new', component: UserEditor, title: 'New user' },
  { path: ':id', component: UserEditor, title: 'Edit user' },
];

export default usersRoutes;
