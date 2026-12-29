
import { TestBed } from '@angular/core/testing';
import { RoleGuard } from './role-guard';
import { Auth } from '../services/auth';
import { Router } from '@angular/router';

describe('RoleGuard', () => {

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        RoleGuard,
        {
          provide: Auth,
          useValue: {
            isLoggedIn: () => true,
            getRole: () => 'ADMIN'
          }
        },
        { provide: Router, useValue: { navigate: () => true } }
      ]
    });
  });

  it('should be created', () => {
    const guard = TestBed.inject(RoleGuard);
    expect(guard).toBeTruthy();
  });

});
