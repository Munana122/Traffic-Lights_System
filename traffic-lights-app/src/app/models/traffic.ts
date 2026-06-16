export interface TrafficLight {
  lightId: number;
  currentColor: 'RED' | 'YELLOW' | 'GREEN';
  secondsRemaining: number;
}

export interface IntersectionNode {
  nodeId: number;
  name: string;
  latitude: number;
  longitude: number;
  isPoliceControlled: boolean;
  trafficLights?: TrafficLight[];
}

export interface RouteResponse {
  routeId: string;
  destinationName: string;
  totalDistanceKm: number;
  estimatedTravelTimeMinutes: number;
  pathCoordinates: [number, number][]; // Array of Lat/Lng tuple lines
  intersectionsEnRoute: IntersectionNode[];
}