import { TestBed } from '@angular/core/testing';
import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { provideRouter } from '@angular/router';
import { authInterceptor } from './auth.interceptor';
import { AuthService } from '../services/auth.service';
import { UserRole } from '../models/api-models';
import { environment } from '../../environments/environment';

describe('authInterceptor', () => {
  let http: HttpClient;
  let httpTesting: HttpTestingController;
  let authService: AuthService;

  beforeEach(() => {
    localStorage.clear();
    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
      ],
    });
    http = TestBed.inject(HttpClient);
    httpTesting = TestBed.inject(HttpTestingController);
    authService = TestBed.inject(AuthService);
  });

  afterEach(() => {
    httpTesting.verify();
    localStorage.clear();
  });

  it('attaches Bearer token to API requests when logged in', () => {
    authService.setSession({
      token: 'jwt-test-token',
      user: {
        userId: '11111111-1111-1111-1111-111111111111',
        username: 'asha',
        email: 'asha@example.com',
        phoneNumber: '9876543210',
        role: UserRole.Bride,
        isVerified: true,
      },
    });

    http.get(`${environment.apiUrl}/profile/user/11111111-1111-1111-1111-111111111111`).subscribe();

    const req = httpTesting.expectOne(
      `${environment.apiUrl}/profile/user/11111111-1111-1111-1111-111111111111`
    );
    expect(req.request.headers.get('Authorization')).toBe('Bearer jwt-test-token');
    req.flush({});
  });

  it('does not attach Authorization header to non-API URLs', () => {
    authService.setSession({
      token: 'jwt-test-token',
      user: {
        userId: '11111111-1111-1111-1111-111111111111',
        username: 'asha',
        email: 'asha@example.com',
        phoneNumber: '9876543210',
        role: UserRole.Bride,
        isVerified: true,
      },
    });

    http.get('https://example.com/public').subscribe();

    const req = httpTesting.expectOne('https://example.com/public');
    expect(req.request.headers.has('Authorization')).toBe(false);
    req.flush({});
  });
});
