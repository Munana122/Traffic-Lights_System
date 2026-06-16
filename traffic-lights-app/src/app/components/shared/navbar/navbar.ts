
// src/app/components/shared/navbar/navbar.ts
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService }   from '../../../services/auth';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  templateUrl: './navbar.html',
  styleUrl: './navbar.css'
})
export class Navbar implements OnInit {

  driverName    = '';
  unreadCount   = 0;

  constructor(
    private auth:   AuthService,
    private router: Router
  ) {}

  ngOnInit(): void {
    const d = this.auth.getCurrentDriver();
    if (d) {
      this.driverName = d.fullName;
    }
  }

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}