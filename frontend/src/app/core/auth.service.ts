import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { AuthResponse } from './models';

const STORAGE_KEY = 'cartwise.session';

/** Keeps track of who is logged in. The session is saved, so it survives a page refresh. */
@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly session = signal<AuthResponse | null>(loadSession());

  readonly user = computed(() => this.session()?.user ?? null);
  readonly isAdmin = computed(() => this.user()?.role === 'Admin');
  readonly token = computed(() => this.session()?.token ?? null);

  register(name: string, email: string, password: string) {
    return this.http
      .post<AuthResponse>(`${environment.apiUrl}/auth/register`, { name, email, password })
      .pipe(tap((session) => this.startSession(session)));
  }

  login(email: string, password: string) {
    return this.http
      .post<AuthResponse>(`${environment.apiUrl}/auth/login`, { email, password })
      .pipe(tap((session) => this.startSession(session)));
  }

  logout() {
    localStorage.removeItem(STORAGE_KEY);
    this.session.set(null);
  }

  private startSession(session: AuthResponse) {
    localStorage.setItem(STORAGE_KEY, JSON.stringify(session));
    this.session.set(session);
  }
}

function loadSession(): AuthResponse | null {
  try {
    const session = JSON.parse(localStorage.getItem(STORAGE_KEY) ?? 'null') as AuthResponse | null;
    const isValid = session !== null && new Date(session.expiresAt) > new Date();
    return isValid ? session : null;
  } catch {
    return null; // the saved text is not valid JSON
  }
}
