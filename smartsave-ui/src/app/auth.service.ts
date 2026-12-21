import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { LoginResponse } from './models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  user = signal<LoginResponse | null>(JSON.parse(localStorage.getItem('user') ?? 'null'));
  role = computed(() => this.user()?.role ?? '');
  isLoggedIn = computed(() => this.user() !== null);

  login(email: string, password: string) {
    return this.http.post<LoginResponse>('/api/auth/login', { email, password });
  }
  register(data: { name: string; email: string; password: string }) {
    return this.http.post<LoginResponse>('/api/auth/register', data);
  }
  saveLogin(res: LoginResponse) {
    localStorage.setItem('token', res.token);
    localStorage.setItem('user', JSON.stringify(res));
    this.user.set(res);
  }
  logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    this.user.set(null);
  }
  homeUrl() {
    return this.role() === 'Admin' ? '/admin' : '/dashboard';
  }
}
