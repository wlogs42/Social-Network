export type Gender = 'Male' | 'Female' | 'Other';

export const GENDERS: readonly Gender[] = ['Male', 'Female', 'Other'];

export interface User {
  id: string;
  username: string;
  accountName: string;
  email: string;
  dateOfBirth: string;
  gender: Gender;
  isActive: boolean;
  createdAt: string;
  lastActivityAt: string;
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
  isActive: boolean;
}

export interface ChangePasswordRequest {
  newPassword: string;
}
