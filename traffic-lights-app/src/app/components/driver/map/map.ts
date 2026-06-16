import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import * as L from 'leaflet';
import { Subscription } from 'rxjs';
import { AuthService } from '../../../services/auth.service';
import { DriverService } from '../../../services/driver.service';
import { TrafficHubService } from '../../../services/traffic-hub';
import { Navbar } from '../../shared/navbar/navbar';

@Component({
  selector: 'app-map',
  standalone: true,
  imports: [CommonModule, FormsModule, Navbar],
  templateUrl: './map.html',
  styleUrl: './map.css'
})
export class Map implements OnInit, OnDestroy {

  private map!: L.Map;
  // Bypasses the class name collision using the global namespace utility explicitly
  private markersMap: globalThis.Map<string, L.Marker> = new globalThis.Map(); 
  private routeLine?: L.Polyline;
  private userMarker?: L.Marker;
  private subscriptions: Subscription = new Subscription();

  destination = '';
  startLocation = '';
  loading = false;
  errorMessage = '';
  intersections: any[] = [];

  private currentLat = -1.9441;
  private currentLng = 30.1038;

  constructor(
    private auth: AuthService,
    private driver: DriverService,
    private trafficHub: TrafficHubService 
  ) {}

  ngOnInit(): void {
    if (!document.getElementById('leaflet-css')) {
      const link = document.createElement('link');
      link.id = 'leaflet-css';
      link.rel = 'stylesheet';
      link.href = 'https://unpkg.com/leaflet@1.9.4/dist/leaflet.css';
      document.head.appendChild(link);
    }

    setTimeout(() => {
      this.initMap();
      this.detectLocation();
      this.listenToLiveTrafficStreams(); 
    }, 100);
  }

  ngOnDestroy(): void {
    if (this.map) this.map.remove();
    this.subscriptions.unsubscribe(); 
  }

  initMap(): void {
    this.map = L.map('map-container', {
      center: [this.currentLat, this.currentLng],
      zoom: 13
    });

   L.tileLayer('https://{s}.basemaps.cartocdn.com/rastertiles/voyager/{z}/{x}/{y}{r}.png', {
      attribution: '© OpenStreetMap contributors © CARTO'
    }).addTo(this.map);
  }

  listenToLiveTrafficStreams(): void {
    // Explicit type declarations bypass type implicit "any" strict compiler flags
    this.subscriptions.add(
      this.trafficHub.getIntersectionUpdates().subscribe((updatedJunction: any) => {
        this.syncRealtimeJunctionState(updatedJunction);
      })
    );

    this.subscriptions.add(
      this.trafficHub.getOverrideAnnouncements().subscribe((overrideData: any) => {
        const localMatch = this.intersections.find(i => i.id === overrideData.intersectionId);
        if (localMatch) {
          localMatch.isPoliceControlled = overrideData.isPoliceControlled;
          this.syncRealtimeJunctionState(localMatch);
        }
      })
    );
  }

  syncRealtimeJunctionState(updatedJunction: any): void {
    const index = this.intersections.findIndex(i => i.id === updatedJunction.id);
    if (index !== -1) {
      this.intersections[index] = updatedJunction;
    }

    const existingMarker = this.markersMap.get(updatedJunction.id);
    if (existingMarker) {
      const color = this.colorOf(updatedJunction.trafficLights?.[0]?.currentColor);
      const isPolice = updatedJunction.isPoliceControlled;

      const updatedHtml = `
        <div style="text-align:center;">
          <div style="width:20px;height:20px;background:${color};
               border-radius:50%;border:3px solid white;margin:auto;
               box-shadow:0 0 10px ${color}88;
               ${isPolice ? 'animation:blink 0.8s infinite;' : ''}"></div>
          <div style="background:rgba(0,0,0,0.72);color:white;font-size:9px;
               padding:2px 5px;border-radius:3px;margin-top:2px;white-space:nowrap;">
            ${updatedJunction.name}
          </div>
        </div>`;

      existingMarker.setIcon(L.divIcon({
        className: '',
        html: updatedHtml,
        iconSize: [90, 38],
        iconAnchor: [45, 10]
      }));

      let popupContent = `<div style="font-family:sans-serif;min-width:160px;">
        <b style="font-size:13px;">${updatedJunction.name}</b><br>
        <small style="color:#888;">${updatedJunction.district ?? 'Kigali'}</small>
        <hr style="margin:6px 0;">`;

      if (isPolice) {
        popupContent += `<div style="color:#f5c542;font-weight:bold;">⚠ Police controlling traffic</div>`;
      } else if (updatedJunction.trafficLights?.length) {
        updatedJunction.trafficLights.forEach((t: any) => {
          const c = this.colorOf(t.currentColor);
          popupContent += `<div style="display:flex;align-items:center;gap:6px;margin:4px 0;">
            <div style="width:10px;height:10px;border-radius:50%;background:${c};"></div>
            <span>${t.direction}: <b style="color:${c}">${t.currentColor}</b> (${t.secondsRemaining}s)</span>
          </div>`;
        });
      }
      popupContent += `</div>`;
      existingMarker.setPopupContent(popupContent);
    }
  }

  detectLocation(): void {
    if (!navigator.geolocation) return;

    navigator.geolocation.getCurrentPosition(pos => {
      this.currentLat = pos.coords.latitude;
      this.currentLng = pos.coords.longitude;
      this.map.setView([this.currentLat, this.currentLng], 14);
      this.placeUserMarker(this.currentLat, this.currentLng);

      fetch(`https://nominatim.openstreetmap.org/reverse?lat=${this.currentLat}&lon=${this.currentLng}&format=json`)
        .then(r => r.json())
        .then(d => this.startLocation = d.address?.road || d.address?.suburb || 'Current location')
        .catch(() => this.startLocation = 'Kigali, Rwanda');
    });
  }

  placeUserMarker(lat: number, lng: number): void {
    if (this.userMarker) this.map.removeLayer(this.userMarker);
    const icon = L.divIcon({
      className: '',
      html: `<div style="width:14px;height:14px;background:#2196F3;
             border-radius:50%;border:3px solid white;
             box-shadow:0 0 10px rgba(33,150,243,0.7);"></div>`,
      iconSize: [14, 14], iconAnchor: [7, 7]
    });
    this.userMarker = L.marker([lat, lng], { icon })
      .addTo(this.map).bindPopup('📍 You are here');
  }

  findRoute(): void {
    if (!this.destination.trim()) {
      this.errorMessage = 'Please enter a destination.';
      return;
    }

    this.loading = true;
    this.errorMessage = '';
    this.clearMap();

    const q = encodeURIComponent(this.destination + ', Kigali, Rwanda');
    fetch(`https://nominatim.openstreetmap.org/search?q=${q}&format=json&limit=1`)
      .then(r => r.json())
      .then(results => {
        if (!results.length) {
          this.errorMessage = 'Place not found. Try a different name.';
          this.loading = false;
          return;
        }
        const dLat = parseFloat(results[0].lat);
        const dLng = parseFloat(results[0].lon);
        this.drawRoute(dLat, dLng);
        this.loadIntersections(dLat, dLng);
      })
      .catch(() => {
        this.errorMessage = 'Could not search location. Check internet.';
        this.loading = false;
      });
  }

  drawRoute(dLat: number, dLng: number): void {
    if (this.routeLine) this.map.removeLayer(this.routeLine);

    this.routeLine = L.polyline(
      [[this.currentLat, this.currentLng], [dLat, dLng]],
      { color: '#e94560', weight: 4, dashArray: '8 5', opacity: 0.85 }
    ).addTo(this.map);

    const destIcon = L.divIcon({
      className: '',
      html: `<div style="width:20px;height:20px;background:#e94560;
             border-radius:50% 50% 50% 0;transform:rotate(-45deg);
             border:3px solid white;box-shadow:0 2px 8px rgba(0,0,0,0.4);"></div>`,
      iconSize: [20, 20], iconAnchor: [10, 20]
    });

    L.marker([dLat, dLng], { icon: destIcon })
      .addTo(this.map)
      .bindPopup(`🏁 ${this.destination}`);

    this.map.fitBounds(
      [[this.currentLat, this.currentLng], [dLat, dLng]],
      { padding: [60, 60] }
    );
  }

  loadIntersections(dLat: number, dLng: number): void {
    this.driver.getRouteIntersections(
      this.currentLat, this.currentLng, dLat, dLng
    ).subscribe({
      next: data => {
        this.intersections = data;
        this.plotMarkers(data);
        this.loading = false;
      },
      error: () => {
        this.errorMessage = 'Could not load traffic data.';
        this.loading = false;
      }
    });
  }

  plotMarkers(data: any[]): void {
    data.forEach(j => {
      const color = this.colorOf(j.trafficLights?.[0]?.currentColor);
      const isPolice = j.isPoliceControlled;

      const icon = L.divIcon({
        className: '',
        html: `<div style="text-align:center;">
          <div style="width:20px;height:20px;background:${color};
               border-radius:50%;border:3px solid white;margin:auto;
               box-shadow:0 0 10px ${color}88;
               ${isPolice ? 'animation:blink 0.8s infinite;' : ''}"></div>
          <div style="background:rgba(0,0,0,0.72);color:white;font-size:9px;
               padding:2px 5px;border-radius:3px;margin-top:2px;white-space:nowrap;">
            ${j.name}
          </div>
        </div>`,
        iconSize: [90, 38], iconAnchor: [45, 10]
      });

      let popup = `<div style="font-family:sans-serif;min-width:160px;">
        <b style="font-size:13px;">${j.name}</b><br>
        <small style="color:#888;">${j.district ?? 'Kigali'}</small>
        <hr style="margin:6px 0;">`;

      if (isPolice) {
        popup += `<div style="color:#f5c542;font-weight:bold;">⚠ Police controlling traffic</div>`;
      } else if (j.trafficLights?.length) {
        j.trafficLights.forEach((t: any) => {
          const c = this.colorOf(t.currentColor);
          popup += `<div style="display:flex;align-items:center;gap:6px;margin:4px 0;">
            <div style="width:10px;height:10px;border-radius:50%;background:${c};"></div>
            <span>${t.direction}: <b style="color:${c}">${t.currentColor}</b> (${t.secondsRemaining}s)</span>
          </div>`;
        });
      }
      popup += `</div>`;

      const m = L.marker(
        [parseFloat(j.latitude), parseFloat(j.longitude)],
        { icon }
      ).addTo(this.map).bindPopup(popup);

      this.markersMap.set(j.id, m);
    });
  }

  clearMap(): void {
    // Parameter explicit type annotation bypasses implicit context errors
    this.markersMap.forEach((m: L.Marker) => this.map.removeLayer(m));
    this.markersMap.clear();
    this.intersections = [];
    if (this.routeLine) this.map.removeLayer(this.routeLine);
  }

  hasPoliceOverride(): boolean {
    return this.intersections.some(i => i.isPoliceControlled);
  }

  policeJunctions(): string {
    return this.intersections
      .filter(i => i.isPoliceControlled)
      .map(i => i.name)
      .join(', ');
  }

  colorOf(c: string): string {
    if (!c) return '#888';
    const s = c.toLowerCase();
    if (s === 'green')        return '#4be874';
    if (s === 'yellow')       return '#f5c542';
    if (s === 'policeyellow') return '#f5c542';
    return '#e84b4b';
  }
}