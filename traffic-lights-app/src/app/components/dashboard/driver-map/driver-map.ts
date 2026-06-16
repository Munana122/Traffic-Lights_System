// src/app/components/dashboard/driver-map/driver-map.component.ts
import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import * as L from 'leaflet';
import { AuthService } from '../../../services/auth.service';

@Component({
  selector: 'app-driver-map',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './driver-map.html',
  styleUrls: ['./driver-map.css']
})
export class DriverMap implements OnInit, OnDestroy {

  private map!: L.Map;
  private markers: L.Marker[] = [];
  private userMarker!: L.Marker;

  startLocation  = '';
  destination    = '';
  loading        = false;
  errorMessage   = '';
  driverName     = '';

  // Kigali coordinates as default center
  private kigaliCenter: L.LatLngTuple = [-1.9441, 30.1038];

  private apiUrl = 'https://localhost:7114/api';

  constructor(private auth: AuthService, private router: Router) {}

  ngOnInit(): void {
    const driver = this.auth.getCurrentDriver();
    if (driver) this.driverName = driver.fullName;

    this.initMap();
    this.getUserLocation();
  }

  ngOnDestroy(): void {
    if (this.map) this.map.remove();
  }

  // ── Initialize Leaflet map centered on Kigali ──────────────────────────
  initMap(): void {
    this.map = L.map('map', {
      center: this.kigaliCenter,
      zoom: 13
    });

    // Free OpenStreetMap tiles — no API key needed
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '© OpenStreetMap contributors'
    }).addTo(this.map);
  }

  // ── Auto detect driver GPS location ───────────────────────────────────
  getUserLocation(): void {
    if (!navigator.geolocation) {
      this.startLocation = 'Kigali, Rwanda';
      return;
    }

    const options: PositionOptions = { timeout: 10000, maximumAge: 60000 };

    navigator.geolocation.getCurrentPosition(
      position => {
        const lat = position.coords.latitude;
        const lng = position.coords.longitude;

        // Move map to driver's actual location
        this.map.setView([lat, lng], 14);

        // Place a blue dot for the driver's position
        const driverIcon = L.divIcon({
          className: '',
          html: `<div style="
            width:16px; height:16px; background:#2196F3;
            border-radius:50%; border:3px solid white;
            box-shadow:0 0 8px rgba(33,150,243,0.8);">
          </div>`,
          iconSize: [16, 16],
          iconAnchor: [8, 8]
        });

        if (this.userMarker) this.map.removeLayer(this.userMarker);
        this.userMarker = L.marker([lat, lng], { icon: driverIcon })
          .addTo(this.map)
          .bindPopup('📍 You are here')
          .openPopup();

        // Reverse geocode with free Nominatim (no API key)
        fetch(`https://nominatim.openstreetmap.org/reverse?lat=${lat}&lon=${lng}&format=json`)
          .then(r => r.json())
          .then(data => {
            const road = data.address?.road || data.address?.suburb || 'Current location';
            this.startLocation = road;
          });
      },
      (err: GeolocationPositionError) => {
        const safe = err.message.replace(/[\r\n]/g, ' ');
        console.warn('Geolocation denied or failed:', safe);
        this.startLocation = 'Kigali, Rwanda';
      },
      options
    );
  }

  // ── Search destination and find traffic lights on route ───────────────
  findRoute(): void {
    if (!this.destination.trim()) {
      this.errorMessage = 'Please enter a destination.';
      return;
    }

    this.loading      = true;
    this.errorMessage = '';

    // Use free Nominatim to geocode the destination text to coordinates
    const query = encodeURIComponent(this.destination + ', Kigali, Rwanda');
    fetch(`https://nominatim.openstreetmap.org/search?q=${query}&format=json&limit=1`)
      .then(r => r.json())
      .then(results => {
        if (!results || results.length === 0) {
          this.errorMessage = 'Location not found. Try a more specific name.';
          this.loading = false;
          return;
        }

        const destLat = parseFloat(results[0].lat);
        const destLng = parseFloat(results[0].lon);

        // Draw a simple line between start and destination
        this.drawRouteLine(destLat, destLng);

        // Ask your .NET backend for intersections along this path
        this.fetchTrafficIntersections(destLat, destLng);
      })
      .catch(() => {
        this.errorMessage = 'Could not geocode destination. Check your internet.';
        this.loading = false;
      });
  }

  // ── Draw a route line on the map ──────────────────────────────────────
  private drawRouteLine(destLat: number, destLng: number): void {
    const startLatLng = this.map.getCenter();

    L.polyline(
      [[startLatLng.lat, startLatLng.lng], [destLat, destLng]],
      { color: '#e94560', weight: 4, dashArray: '8 6', opacity: 0.8 }
    ).addTo(this.map);

    // Add destination marker
    const destIcon = L.divIcon({
      className: '',
      html: `<div style="
        width:20px; height:20px; background:#e94560;
        border-radius:50% 50% 50% 0; transform:rotate(-45deg);
        border:3px solid white; box-shadow:0 2px 8px rgba(0,0,0,0.4);">
      </div>`,
      iconSize: [20, 20],
      iconAnchor: [10, 20]
    });

    L.marker([destLat, destLng], { icon: destIcon })
      .addTo(this.map)
      .bindPopup(`🏁 ${this.destination}`)
      .openPopup();

    // Fit the map to show both points
    this.map.fitBounds([[startLatLng.lat, startLatLng.lng], [destLat, destLng]], {
      padding: [50, 50]
    });
  }

  // ── Call your .NET backend for intersections ──────────────────────────
  private fetchTrafficIntersections(destLat: number, destLng: number): void {
    const center = this.map.getCenter();

    const payload = {
      startLatitude:  center.lat,
      startLongitude: center.lng,
      destLatitude:   destLat,
      destLongitude:  destLng
    };

    fetch(`${this.apiUrl}/RouteNavigation/explore-path`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    })
    .then(r => r.json())
    .then(intersections => {
      this.clearMarkers();
      this.plotIntersections(intersections);
      this.loading = false;
    })
    .catch(() => {
      this.errorMessage = 'Could not fetch traffic data from server.';
      this.loading = false;
    });
  }

  // ── Plot each traffic light intersection on the map ───────────────────
  private plotIntersections(intersections: any[]): void {
    intersections.forEach(junction => {
      const color = this.getColor(junction.trafficLights?.[0]?.currentColor);

      const lightIcon = L.divIcon({
        className: '',
        html: `
          <div style="text-align:center;">
            <div style="
              width:22px; height:22px; background:${color};
              border-radius:50%; border:3px solid white;
              box-shadow:0 0 12px ${color}88; margin:auto;">
            </div>
            <div style="
              background:rgba(0,0,0,0.75); color:white;
              font-size:10px; padding:2px 5px; border-radius:4px;
              margin-top:2px; white-space:nowrap;">
              ${junction.name}
            </div>
          </div>`,
        iconSize: [80, 40],
        iconAnchor: [40, 11]
      });

      // Build popup showing all light directions
      let popupHtml = `<div style="font-family:sans-serif; min-width:160px;">
        <b style="font-size:13px;">${junction.name}</b><br>
        <small style="color:#888;">${junction.district ?? 'Kigali'}</small><hr style="margin:6px 0;">`;

      if (junction.trafficLights?.length) {
        junction.trafficLights.forEach((light: any) => {
          const c = this.getColor(light.currentColor);
          popupHtml += `
            <div style="display:flex; align-items:center; gap:8px; margin:4px 0;">
              <div style="width:12px;height:12px;border-radius:50%;background:${c};flex-shrink:0;"></div>
              <span>${light.direction}: <b style="color:${c}">${light.currentColor}</b>
              (${light.secondsRemaining}s)</span>
            </div>`;
        });
      } else {
        popupHtml += `<small>No light data available</small>`;
      }

      popupHtml += `</div>`;

      const marker = L.marker(
        [parseFloat(junction.latitude), parseFloat(junction.longitude)],
        { icon: lightIcon }
      )
      .addTo(this.map)
      .bindPopup(popupHtml);

      this.markers.push(marker);
    });
  }

  private clearMarkers(): void {
    this.markers.forEach(m => this.map.removeLayer(m));
    this.markers = [];
  }

  private getColor(color: string): string {
    if (!color) return '#888';
    const c = color.toLowerCase();
    if (c === 'green')       return '#4be874';
    if (c === 'yellow')      return '#f5c542';
    if (c === 'policeyellow') return '#f5c542';
    return '#e84b4b'; // red
  }

  logout(): void {
    this.auth.logout();
    this.router.navigate(['/login']);
  }
}