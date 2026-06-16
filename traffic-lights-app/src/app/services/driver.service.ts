// src/app/services/driver.service.ts
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Driver, UpdateDriverDto, Notification } from '../models/driver';

@Injectable({ providedIn: 'root' })
export class DriverService {

  private apiUrl = 'https://localhost:7114/api';

  constructor(private http: HttpClient) {}

  getById(id: number): Observable<Driver> {
    return this.http.get<Driver>(`${this.apiUrl}/Drivers/${id}`);
  }

  update(id: number, dto: UpdateDriverDto): Observable<Driver> {
    return this.http.put<Driver>(`${this.apiUrl}/Drivers/${id}`, dto);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/Drivers/${id}`);
  }

  getNotifications(driverId: number): Observable<Notification[]> {
    return this.http.get<Notification[]>(`${this.apiUrl}/Drivers/${driverId}/notifications`);
  }

  markNotificationRead(notifId: number): Observable<void> {
    return this.http.patch<void>(`${this.apiUrl}/Drivers/notifications/${notifId}/read`, {});
  }

  getRouteIntersections(startLat: number, startLng: number,
                        destLat: number,  destLng: number): Observable<any[]> {
    return this.http.post<any[]>(`${this.apiUrl}/RouteNavigation/explore-path`, {
      startLatitude:  startLat,
      startLongitude: startLng,
      destLatitude:   destLat,
      destLongitude:  destLng
    });
  }
}