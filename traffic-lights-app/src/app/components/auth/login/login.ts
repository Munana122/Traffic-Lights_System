import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../services/auth.service';
import { Driver, LoginDto } from '../../../models/driver';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  dto: LoginDto = { licenseNumber: '', vehiclePlate: '' };
  errorMessage  = '';
  loading       = false;

  constructor(private auth: AuthService, private router: Router) {}

  onLogin(): void {
    if (!this.dto.licenseNumber || !this.dto.vehiclePlate) {
      this.errorMessage = 'Please fill in all fields.';
      return;
    }

    this.loading      = true;
    this.errorMessage = '';

    this.auth.login(this.dto).subscribe({
      next: (drivers: Driver[]) => {
        const match = drivers.find(
          (d: Driver) => d.licenseNumber === this.dto.licenseNumber &&
                         d.vehiclePlate  === this.dto.vehiclePlate
        );

        if (match) {
          this.auth.saveLoggedInDriver(match);
          this.router.navigate(['/map']);
        } else {
          this.errorMessage = 'Invalid license number or vehicle plate.';
        }

        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Could not connect to server. Try again.';
        this.loading      = false;
      }
    });
  }
}
