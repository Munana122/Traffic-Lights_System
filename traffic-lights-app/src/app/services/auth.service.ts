import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  // Update this URL to match your ASP.NET Core Web API address
  private apiUrl = 'https://localhost:7071/api/auth'; 

  constructor(private http: HttpClient) {}
  login(credentials: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/login`, credentials);
  }
  

  /**
   * Sends driver registration payload to the .NET Backend API
   */
  registerDriver(driverData: any): Observable<any> {
    return this.http.post(`${this.apiUrl}/register`, driverData);
  }

  /**
   * PERSISTENCE METHOD: Saves the authenticated driver session details 
   * to LocalStorage so components and route guards can read it.
   */
  saveLoggedInDriver(driverData: any): void {
    localStorage.setItem('current_driver', JSON.stringify(driverData));
  }

  /**
   * Reads and parses the active session object from LocalStorage
   */
  getCurrentDriver(): any {
    const driver = localStorage.getItem('current_driver');
    return driver ? JSON.parse(driver) : null;
  }

  /**
   * Clears out active credentials when a driver signs out
   */
  logout(): void {
    localStorage.removeItem('current_driver');
  }
}