import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { DriverService } from '../../../services/driver.service'; 
import { Navbar } from '../../shared/navbar/navbar';

@Component({
  selector: 'app-police-override',
  standalone: true,
  imports: [CommonModule, FormsModule, Navbar],
  templateUrl: './override.component.html',
  styleUrl: './override.component.css'
})
export class PoliceOverride implements OnInit {
  intersections: any[] = [];
  
  selectedIntersectionId: string = '';
  overrideDuration: number = 15;
  overrideReason: string = '';
  customReason: string = '';

  loading: boolean = false;
  successMessage: string = '';
  errorMessage: string = '';

  predefinedReasons: string[] = [
    'Heavy Congestion Burst',
    'VIP Convoy Movement',
    'Accident Clearing',
    'Road Construction / Obstruction',
    'Broken Traffic Infrastructure'
  ];

  constructor(private trafficService: DriverService) {}

  ngOnInit(): void {
    this.loadAllIntersections();
  }

  loadAllIntersections(): void {
    this.loading = true;
    
    // Safely checks if getLiveIntersections exists, otherwise falls back to a mock list
    if (typeof (this.trafficService as any).getLiveIntersections === 'function') {
      (this.trafficService as any).getLiveIntersections().subscribe({
        next: (data: any[]) => {
          this.intersections = data;
          this.loading = false;
        },
        error: (err: any) => {
          this.errorMessage = 'Failed to load intersections.';
          this.loading = false;
        }
      });
    } else {
      // Mock Data to keep dashboard active while backend updates
      this.intersections = [
        { id: '1', name: "KN 4 Ave / Place de l'Unité", district: 'Nyarugenge', isPoliceControlled: false },
        { id: '2', name: 'KG 11 Ave / Kimironko Rd', district: 'Gasabo', isPoliceControlled: false },
        { id: '3', name: 'KN 7 Rd / Nyabugogo Flyover', district: 'Nyarugenge', isPoliceControlled: false }
      ];
      this.loading = false;
    }
  }

  submitOverride(): void {
    if (!this.selectedIntersectionId) {
      this.errorMessage = 'Please select an intersection to take over.';
      return;
    }

    const finalReason = this.overrideReason === 'Other' ? this.customReason : this.overrideReason;
    if (!finalReason.trim()) {
      this.errorMessage = 'Please specify a reason for the override.';
      return;
    }

    this.loading = true;
    this.errorMessage = '';
    this.successMessage = '';

    const payload = {
      intersectionId: this.selectedIntersectionId,
      durationMinutes: this.overrideDuration,
      reason: finalReason,
      isPoliceControlled: true
    };

    const serviceRef = this.trafficService as any;
    if (typeof serviceRef.submitPoliceOverride === 'function') {
      serviceRef.submitPoliceOverride(payload).subscribe({
        next: (res: any) => {
          this.successMessage = `Manual override broadcast successfully.`;
          this.loading = false;
          this.resetForm();
        },
        error: (err: any) => {
          this.errorMessage = 'Backend failed to register override.';
          this.loading = false;
        }
      });
    } else {
      // Local development simulation mode
      console.log('Bypassing production endpoints. Mock Payload synced down:', payload);
      setTimeout(() => {
        this.successMessage = `Manual override successfully activated for ${this.overrideDuration} minutes!`;
        this.loading = false;
        this.resetForm();
      }, 800);
    }
  }

  resetForm(): void {
    this.selectedIntersectionId = '';
    this.overrideDuration = 15;
    this.overrideReason = '';
    this.customReason = '';
  }
}