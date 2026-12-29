
import { TestBed } from '@angular/core/testing';
import { AuthGuard } from './auth-guard';
import { Auth } from '../services/auth';
import { Router } from '@angular/router';

describe('AuthGuard', () => {

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        AuthGuard,
        { provide: Auth, useValue: { isLoggedIn: () => true } },
        { provide: Router, useValue: { navigate: () => true } }
      ]
    });
  });

  it('should be created', () => {
    const guard = TestBed.inject(AuthGuard);
    expect(guard).toBeTruthy();
  });

});
