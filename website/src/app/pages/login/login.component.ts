import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiService, extractApiError } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { LoginPayload, isStaffRole } from '../../models/api-models';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.css'],
})
export class LoginComponent {
  credentials: LoginPayload = {
    email: '',
    password: '',
  };
  isSubmitting = false;
  errorMessage = '';

  constructor(
    private apiService: ApiService,
    private authService: AuthService,
    private router: Router
  ) {}

  login(): void {
    this.errorMessage = '';
    this.isSubmitting = true;

    this.apiService.login(this.credentials).subscribe({
      next: (res) => {
        this.isSubmitting = false;
        this.authService.setSession(res);
        if (isStaffRole(res.user.role)) {
          this.router.navigate(['/admin']);
        } else {
          this.router.navigate(['/dashboard']);
        }
      },
      error: (err) => {
        this.isSubmitting = false;
        this.errorMessage = extractApiError(err, 'Invalid email or password');
      },
    });
  }
}
