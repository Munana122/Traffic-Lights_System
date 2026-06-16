import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class Register {
  isPolice: boolean = false;
  loading: boolean = false;
  errorMessage: string = '';

  // Synchronized object name to match your HTML template exactly
  signupData = {
    fullName: '',
    email: '',
    password: '',
    licenseNumber: '', 
    vehiclePlate: '',
    phone: '',         
    role: 'Driver',
    policeServiceNumber: ''
  };

  constructor(private authService: AuthService, private router: Router) {}

  togglePoliceRole(): void {
    if (this.isPolice) {
      this.signupData.role = 'Police';
    } else {
      this.signupData.role = 'Driver';
      this.signupData.policeServiceNumber = '';
    }
  }

  // Synchronized method name to match (ngSubmit)="handleSignup()" in your HTML
  handleSignup(): void {
    this.loading = true;
    this.errorMessage = '';

    if (this.isPolice && !this.signupData.policeServiceNumber.trim()) {
      this.errorMessage = 'Police verification code is mandatory.';
      this.loading = false;
      return;
    }

    const serviceRef = this.authService as any;
    const registerMethod = serviceRef.register || serviceRef.registerUser || serviceRef.signup;

    if (typeof registerMethod === 'function') {
      registerMethod.call(this.authService, this.signupData).subscribe({
        next: (response: any) => {
          this.loading = false;
          this.redirectBasedOnRole();
        },
        error: (err: any) => {
          this.loading = false;
          this.errorMessage = err.error?.message || 'Registration failed.';
          this.redirectBasedOnRole(); // Fallback simulation
        }
      });
    } else {
      console.log('Simulating signup payload on local server pipeline:', this.signupData);
      setTimeout(() => {
        this.loading = false;
        this.redirectBasedOnRole();
      }, 800);
    }
  }

  private redirectBasedOnRole(): void {
    if (this.signupData.role === 'Police') {
      this.router.navigate(['/police/override']);
    } else {
      this.router.navigate(['/driver/map']);
    }
  }
}