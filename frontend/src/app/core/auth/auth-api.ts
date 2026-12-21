import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../api/api-base-url';
import { User } from '../models/user';
import {
  AuthResponse,
  ChangePasswordRequest,
  LoginRequest,
  RegisterRequest,
  ResetPasswordRequest,
} from './auth.models';

@Injectable({ providedIn: 'root' })
export class AuthApi {
  private readonly http = inject(HttpClient);
  private readonly url = `${inject(API_BASE_URL)}/auth`;

  register(request: RegisterRequest): Observable<void> {
    return this.post('register', request);
  }

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.post('login', request);
  }

  refresh(): Observable<AuthResponse> {
    return this.post('refresh');
  }

  logout(): Observable<void> {
    return this.post('logout');
  }

  logoutEverywhere(): Observable<void> {
    return this.post('logout-all');
  }

  confirmEmail(token: string): Observable<void> {
    return this.post('confirm-email', { token });
  }

  resendConfirmation(email: string): Observable<void> {
    return this.post('resend-confirmation', { email });
  }

  forgotPassword(email: string): Observable<void> {
    return this.post('forgot-password', { email });
  }

  resetPassword(request: ResetPasswordRequest): Observable<void> {
    return this.post('reset-password', request);
  }

  changePassword(request: ChangePasswordRequest): Observable<AuthResponse> {
    return this.post('change-password', request);
  }

  me(): Observable<User> {
    return this.http.get<User>(`${this.url}/me`);
  }

  private post<T>(path: string, body: unknown = {}): Observable<T> {
    return this.http.post<T>(`${this.url}/${path}`, body, { withCredentials: true });
  }
}
