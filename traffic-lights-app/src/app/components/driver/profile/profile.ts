// src/app/components/driver/profile/profile.ts
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../services/auth.service';
import { DriverService } from '../../../services/driver.service';
import { Driver, UpdateDriverDto } from '../../../models/driver';
import { Navbar } from '../../shared/navbar/navbar';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, FormsModule, Navbar],
  templateUrl: './profile.html',
  styleUrl: './profile.css'
})
export class Profile implements OnInit {

  driver!: Driver;
  dto: UpdateDriverDto = { fullName: '', vehiclePlate: '', phone: '' };

  editing        = false;
  loading        = false;
  deleteConfirm  = false;
  successMessage = '';
  errorMessage   = '';

  constructor(
    private auth:    AuthService,
    private driverSvc: DriverService,
    private router:  Router
  ) {}

  ngOnInit(): void {
    const d = this.auth.getCurrentDriver();
    if (!d) { this.router.navigate(['/login']); return; }

    this.driverSvc.getById(d.driverId).subscribe({
      next: data => {
        this.driver     = data;
        this.dto.fullName    = data.fullName;
        this.dto.vehiclePlate = data.vehiclePlate;
        this.dto.phone       = data.phone ?? '';
      },
      error: () => this.errorMessage = 'Could not load profile.'
    });
  }

  startEdit(): void {
    this.editing = true;
    this.successMessage = '';
    this.errorMessage   = '';
  }

  cancelEdit(): void {
    this.editing = false;
    this.dto.fullName     = this.driver.fullName;
    this.dto.vehiclePlate = this.driver.vehiclePlate;
    this.dto.phone        = this.driver.phone ?? '';
  }

  saveChanges(): void {
    if (!this.dto.fullName || !this.dto.vehiclePlate) {
      this.errorMessage = 'Full name and vehicle plate are required.';
      return;
    }

    this.loading = true;
    this.driverSvc.update(this.driver.driverId, this.dto).subscribe({
      next: updated => {
        this.driver         = updated;
        this.auth.saveLoggedInDriver(updated);
        this.editing        = false;
        this.loading        = false;
        this.successMessage = 'Profile updated successfully.';
      },
      error: () => {
        this.errorMessage = 'Update failed. Try again.';
        this.loading      = false;
      }
    });
  }

  confirmDelete(): void { this.deleteConfirm = true; }
  cancelDelete():  void { this.deleteConfirm = false; }

  deleteAccount(): void {
    this.loading = true;
    this.driverSvc.delete(this.driver.driverId).subscribe({
      next: () => {
        this.auth.logout();
        this.router.navigate(['/login']);
      },
      error: () => {
        this.errorMessage   = 'Could not delete account.';
        this.loading        = false;
        this.deleteConfirm  = false;
      }
    });
  }

  initials(): string {
    return this.driver?.fullName
      .split(' ').map(w => w[0]).join('').toUpperCase().slice(0, 2) ?? '?';
  }
}