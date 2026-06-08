import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import { Router } from '@angular/router';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private http = inject(HttpClient);
  private router = inject(Router);
  private baseUrl = 'https://localhost:7291/api';

  private currentUserSubject = new BehaviorSubject<any>(null);
  public currentUser$ = this.currentUserSubject.asObservable();

  constructor() {
    const token = localStorage.getItem('token');
    if (token) {
      // In a real app we'd decode JWT, for now we just verify existence
      this.currentUserSubject.next({ token });
    }
  }

  get isAuthed() {
    return !!localStorage.getItem('token');
  }

  private getAuthHeaders() {
    return new HttpHeaders().set('Authorization', `Bearer ${localStorage.getItem('token')}`);
  }

  login(credentials: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/auth/login`, credentials).pipe(
      tap((res: any) => {
        localStorage.setItem('token', res.token);
        this.currentUserSubject.next(res.user);
      })
    );
  }

  register(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/auth/register`, data);
  }

  logout() {
    localStorage.removeItem('token');
    this.currentUserSubject.next(null);
    this.router.navigate(['/auth']);
  }

  getHotels(search?: string): Observable<any> {
    const url = search ? `${this.baseUrl}/hotels?search=${search}` : `${this.baseUrl}/hotels`;
    return this.http.get(url);
  }

  getHotel(id: number): Observable<any> {
    return this.http.get(`${this.baseUrl}/hotels/${id}`);
  }

  createBooking(data: any): Observable<any> {
    return this.http.post(`${this.baseUrl}/bookings`, data, { headers: this.getAuthHeaders() });
  }

  getMyBookings(): Observable<any> {
    return this.http.get(`${this.baseUrl}/bookings/my-bookings`, { headers: this.getAuthHeaders() });
  }
}
