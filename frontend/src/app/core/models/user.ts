export type Gender = 'Male' | 'Female' | 'Other';

export type Role = 'User' | 'Admin';

export const GENDERS: readonly Gender[] = ['Male', 'Female', 'Other'];

export const ROLES: readonly Role[] = ['User', 'Admin'];

export interface User {
  id: string;
  username: string;
  accountName: string;
  email: string;
  emailConfirmed: boolean;
  role: Role;
  dateOfBirth: string;
  gender: Gender;
  isActive: boolean;
  createdAt: string;
  lastActivityAt: string;
  lastLoginAt: string | null;
}

export interface UserProfile {
  username: string;
  accountName: string;
  email: string;
  dateOfBirth: string;
  gender: Gender;
}

export interface CreateUserRequest extends UserProfile {
  password: string;
}

export interface UpdateUserRequest extends UserProfile {
  isActive?: boolean;
  role?: Role;
}
