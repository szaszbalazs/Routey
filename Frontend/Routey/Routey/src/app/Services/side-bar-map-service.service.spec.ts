import { TestBed } from '@angular/core/testing';

import { SideBarMapServiceService } from './side-bar-map-service.service';

describe('SideBarMapServiceService', () => {
  let service: SideBarMapServiceService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(SideBarMapServiceService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
