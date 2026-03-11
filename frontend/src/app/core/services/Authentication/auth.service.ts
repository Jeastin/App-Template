import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';
import { isBrowser } from '../../utils/browser.utils';
import { LoginRequest } from '../../../shared/models/LoginRequest';
import { Router } from '@angular/router';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly TOKEN_KEY = 'access_token';
  private readonly API_URL = 'https://localhost:7236/api/auth';

  isAuthenticated = signal<boolean>(false);

  constructor(private http: HttpClient, private router: Router) {
    if (isBrowser()) {
      this.isAuthenticated.set(!!this.getToken());
    }
  }

  login(username: string, password: string) {
    const request: LoginRequest = {
      username,
      password
    };

    return this.http.post<any>(`${this.API_URL}/login`, request).pipe(
      tap(res => {
        if (!res?.token) {
          throw new Error('Respuesta sin Token');
        }

        if (isBrowser()) {
          localStorage.setItem(this.TOKEN_KEY, res.token);
          this.isAuthenticated.set(true);
          this.router.navigate(['/']);
        }
      })
    );
  }

  logout() {
    if (isBrowser()) {
      localStorage.removeItem(this.TOKEN_KEY);
      this.isAuthenticated.set(false);
    }
  }

  getToken(): string | null {
    if (!isBrowser()) return null;
    return localStorage.getItem(this.TOKEN_KEY);
  }
}