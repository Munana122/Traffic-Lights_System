// src/app/models/driver.ts
export interface Driver {
  driverId:      number;
  fullName:      string;
  licenseNumber: string;
  vehiclePlate:  string;
  phone?:        string;
}

export interface CreateDriverDto {
  fullName:      string;
  licenseNumber: string;
  vehiclePlate:  string;
  phone?:        string;
}

export interface LoginDto {
  licenseNumber: string;
  vehiclePlate:  string;
}

export interface UpdateDriverDto {
  fullName:      string;
  vehiclePlate:  string;
  phone?:        string;
}

export interface Notification {
  notificationId:   number;
  intersectionName: string;
  message:          string;
  sentAt:           string;
  isRead:           boolean;
}

export interface IntersectionStatus {
  intersectionId:     number;
  intersectionName:   string;
  district:           string;
  currentColor:       string;
  secondsRemaining:   number;
  isPoliceControlled: boolean;
  latitude:           number;
  longitude:          number;
  warning?:           string;
}