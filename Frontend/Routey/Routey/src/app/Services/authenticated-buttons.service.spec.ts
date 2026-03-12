import { TestBed } from '@angular/core/testing';

import { AuthenticatedButtonsService } from './authenticated-buttons.service';

describe('AuthenticatedButtonsService', () => {
  let service: AuthenticatedButtonsService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(AuthenticatedButtonsService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
