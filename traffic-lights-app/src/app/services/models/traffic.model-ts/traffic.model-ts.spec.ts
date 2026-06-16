import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TrafficModelTs } from './traffic.model-ts';

describe('TrafficModelTs', () => {
  let component: TrafficModelTs;
  let fixture: ComponentFixture<TrafficModelTs>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TrafficModelTs],
    }).compileComponents();

    fixture = TestBed.createComponent(TrafficModelTs);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
