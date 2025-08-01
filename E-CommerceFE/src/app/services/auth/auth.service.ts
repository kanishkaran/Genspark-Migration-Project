import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environment/environment';
import { LoginRequest, LoginResponse, RegisterUser } from '../../models/auth.model';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly baseUrl: string = `${environment.apiUrl}/Auth`
  currentUserSubject = new BehaviorSubject<any>(null);
  currUser$ = this.currentUserSubject.asObservable();

  constructor(private http: HttpClient) {
    this.loadStoredUser()
  }

  loadStoredUser() {
    var currUser = this.getUser()
    this.currentUserSubject.next(currUser);

  }

  getUser() {
    const user = {
      username: localStorage.getItem('username'),
      roleName: localStorage.getItem('role')
    }
    return user
  }



  login(loginRequest: LoginRequest): Observable<LoginResponse> {
    return this.http.post(`${this.baseUrl}/login`, loginRequest).pipe(
      tap((res: any) => {
        console.log(res)
        this.storeData(res);
        this.currentUserSubject.next({ username: res.userName, role: res.role })
      })
    )
  }

  logout() {
    localStorage.removeItem('accessToken');
    localStorage.removeItem('refreshToken');
    localStorage.removeItem('role');
    localStorage.removeItem('userId');
    localStorage.removeItem('username');
    this.currentUserSubject.next(null);
  }

  register(registerRequest: RegisterUser) {
    return this.http.post(`${environment.apiUrl}/User`, registerRequest);
  }
  refreshToken(): Observable<any> {
    const refreshToken = localStorage.getItem('refreshToken');
    return this.http.post<any>(`${this.baseUrl}/refresh`, { refreshToken }).pipe(
      tap(res => this.storeData(res))
    );
  }
  getRefreshToken() {
    return localStorage.getItem('refreshToken');
  }

  storeData(res: LoginResponse) {
    localStorage.setItem('accessToken', res.accessToken);
    localStorage.setItem('refreshToken', res.refreshToken);
    localStorage.setItem('userId', res.userId.toString());
    localStorage.setItem('username', res.userName);
    localStorage.setItem('role', res.role);
  }

  isAdmin(): boolean {
    var role: string | null = localStorage.getItem('role')
    return role?.toLowerCase() === "admin";
  }

  isAuthenticated(): boolean {
    return !!this.getAccessToken();
  }

  getAccessToken(): string | null {
    return localStorage.getItem('accessToken');
  }

}
