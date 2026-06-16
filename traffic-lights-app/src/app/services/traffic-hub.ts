import { Injectable } from '@angular/core';
import { HubConnection, HubConnectionBuilder } from '@microsoft/signalr';
import { Observable, Subject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class TrafficHubService {
  private hubConnection!: HubConnection;
  private intersectionUpdates = new Subject<any>();
  private policeOverrideAnnouncements = new Subject<any>();

  constructor() {
    this.initSignalRConnection();
  }

  private initSignalRConnection(): void {
    this.hubConnection = new HubConnectionBuilder()
      .withUrl('http://localhost:5291/trafficHub') 
      .withAutomaticReconnect()
      .build();

    this.hubConnection.start()
      .then(() => console.log('SignalR Traffic Hub connection established successfully.'))
      .catch((err: any) => console.error('Error establishing SignalR streaming link socket:', err)); // Explicit type added

    this.hubConnection.on('ReceiveIntersectionUpdate', (updatedJunction: any) => {
      this.intersectionUpdates.next(updatedJunction);
    });

    this.hubConnection.on('ReceivePoliceOverride', (overridePayload: any) => {
      this.policeOverrideAnnouncements.next(overridePayload);
    });
  }

  getIntersectionUpdates(): Observable<any> {
    return this.intersectionUpdates.asObservable();
  }

  getOverrideAnnouncements(): Observable<any> {
    return this.policeOverrideAnnouncements.asObservable();
  }
}