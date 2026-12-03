
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable, of } from 'rxjs';
import { catchError, map, tap } from 'rxjs/operators';
import { environment } from '../environments/environment';

export interface AuthResponse {
  token: string | null;
  userId: string;
  email: string;
  fullName: string;
  tenantId: number;
  roles: string[];
}

interface LoginRequest {
  email: string;
  password: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly baseUrl = `${environment.apiBaseUrl}/Auth`;

  private accessToken: string | null = null;
  private currentUserSubject =
    new BehaviorSubject<AuthResponse | null>(null);

  readonly currentUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient) {}

  get currentUser(): AuthResponse | null {
    return this.currentUserSubject.value;
  }

  get token(): string | null {
    return this.accessToken;
  }

  get isAuthenticated(): boolean {
    return !!this.accessToken && this.hasAdminRole();
  }

  login(email: string, password: string): Observable<AuthResponse> {
    const request: LoginRequest = { email, password };

    return this.http.post<AuthResponse>(
      `${this.baseUrl}/login`,
      request,
      { withCredentials: true }
    ).pipe(
      tap(response => this.setSession(response))
    );
  }

  refreshSession(): Observable<boolean> {
    return this.http.post<AuthResponse>(
      `${this.baseUrl}/refresh-token`,
      {},
      { withCredentials: true }
    ).pipe(
      tap(response => this.setSession(response)),
      map(() => this.isAuthenticated),
      catchError(() => {
        this.clearSession();
        return of(false);
      })
    );
  }

  logout(): Observable<unknown> {
    return this.http.post(
      `${this.baseUrl}/logout`,
      {},
      { withCredentials: true }
    ).pipe(
      tap(() => this.clearSession()),
      catchError(error => {
        this.clearSession();
        throw error;
      })
    );
  }

  hasAdminRole(): boolean {
    const roles = this.currentUser?.roles ?? [];

    return roles.some(role =>
      ['Admin', 'SuperAdmin'].includes(role.toLowerCase()) ||
      ['admin', 'superadmin'].includes(role.toLowerCase())
    );
  }

  private setSession(response: AuthResponse): void {
    if (!response.token) {
      this.clearSession();
      throw new Error('Access token was not returned by the API.');
    }

    this.accessToken = response.token;
    this.currentUserSubject.next(response);
  }

  clearSession(): void {
    this.accessToken = null;
    this.currentUserSubject.next(null);
  }
}
