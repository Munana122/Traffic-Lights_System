// src/app/services/auth.service.ts
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { Driver, CreateDriverDto, LoginDto } from '../models/driver';

@Injectable({ providedIn: 'root' })
export class AuthService {

  private apiUrl = 'https://localhost:7114/api';
  private readonly DRIVER_KEY = 'current_driver';

  constructor(private http: HttpClient) {}

  // ── Register ────────────────────────────────────────────────────────
  register(dto: CreateDriverDto): Observable<Driver> {
    return this.http.post<Driver>(`${this.apiUrl}/Drivers`, dto).pipe(
      tap(driver => this.saveDriver(driver))
    );
  }

  // ── Login ───────────────────────────────────────────────────────────
  // ✅ Returns Driver[] so the component can do the match check
  // ✅ Removed the tap find() — component handles matching now
  login(dto: LoginDto): Observable<Driver[]> {
    return this.http.get<Driver[]>(`${this.apiUrl}/Drivers`);
  }

  // ── Save matched driver after login (called from component) ─────────
  saveLoggedInDriver(driver: Driver): void {
    this.saveDriver(driver);
  }

  // ── Logout ──────────────────────────────────────────────────────────
  logout(): void {
    localStorage.removeItem(this.DRIVER_KEY);
  }

  // ── Check if a driver is logged in ──────────────────────────────────
  isLoggedIn(): boolean {
    return !!localStorage.getItem(this.DRIVER_KEY);
  }

  // ── Get the current logged in driver ────────────────────────────────
  getCurrentDriver(): Driver | null {
    const data = localStorage.getItem(this.DRIVER_KEY);
    return data ? JSON.parse(data) : null;
  }

  // ── Private: save to localStorage ───────────────────────────────────
  private saveDriver(driver: Driver): void {
    localStorage.setItem(this.DRIVER_KEY, JSON.stringify(driver));
  }
}