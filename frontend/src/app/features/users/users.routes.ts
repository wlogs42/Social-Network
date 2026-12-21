import { Routes } from '@angular/router';
import { adminGuard } from '../../core/auth/auth.guards';
import { UserEditor } from './pages/user-editor/user-editor';
import { UserList } from './pages/user-list/user-list';

const usersRoutes: Routes = [
  { path: '', component: UserList, title: 'Users' },
  { path: 'new', component: UserEditor, canMatch: [adminGuard], title: 'New user' },
  { path: ':id', component: UserEditor, title: 'Edit user' },
];

export default usersRoutes;
