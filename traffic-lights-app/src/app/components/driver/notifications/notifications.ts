// src/app/components/driver/notifications/notifications.ts
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { AuthService } from '../../../services/auth.service';
import { DriverService } from '../../../services/driver.service';
import { Notification } from '../../../models/driver';
import { Navbar } from '../../shared/navbar/navbar';

@Component({
  selector: 'app-notifications',
  standalone: true,
  imports: [CommonModule, Navbar],
  templateUrl: './notifications.html',
  styleUrl: './notifications.css'
})
export class Notifications implements OnInit {

  items:   Notification[] = [];
  loading = true;
  error   = '';

  constructor(private auth: AuthService, private driver: DriverService) {}

  ngOnInit(): void {
    const d = this.auth.getCurrentDriver();
    if (d) this.loadNotifications(d.driverId);
  }

  loadNotifications(id: number): void {
    this.loading = true;
    this.driver.getNotifications(id).subscribe({
      next: data => {
        this.items   = data.sort((a, b) =>
          new Date(b.sentAt).getTime() - new Date(a.sentAt).getTime()
        );
        this.loading = false;
      },
      error: () => {
        this.error   = 'Could not load notifications.';
        this.loading = false;
      }
    });
  }

  markRead(notif: Notification): void {
    if (notif.isRead) return;
    this.driver.markNotificationRead(notif.notificationId).subscribe({
      next: () => notif.isRead = true,
      error: () => {}
    });
  }

  markAllRead(): void {
    this.items.filter(n => !n.isRead).forEach(n => this.markRead(n));
  }

  unreadCount(): number {
    return this.items.filter(n => !n.isRead).length;
  }

  timeAgo(dateStr: string): string {
    const diff = (Date.now() - new Date(dateStr).getTime()) / 1000;
    if (diff < 60)   return 'Just now';
    if (diff < 3600) return `${Math.floor(diff / 60)}m ago`;
    if (diff < 86400)return `${Math.floor(diff / 3600)}h ago`;
    return `${Math.floor(diff / 86400)}d ago`;
  }

  iconOf(msg: string): string {
    if (msg.toLowerCase().includes('police')) return '👮';
    if (msg.toLowerCase().includes('accident')) return '🚨';
    if (msg.toLowerCase().includes('resuming')) return '✅';
    if (msg.toLowerCase().includes('jam')) return '🚗';
    return '🚦';
  }
}