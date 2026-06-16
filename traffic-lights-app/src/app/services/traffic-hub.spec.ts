import { TestBed } from '@angular/core/testing';

import { TrafficHub } from './traffic-hub';

describe('TrafficHub', () => {
  let service: TrafficHub;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(TrafficHub);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
