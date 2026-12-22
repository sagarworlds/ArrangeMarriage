import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { ApiService, extractApiError } from '../../services/api.service';
import { RegisterPayload, UserRole } from '../../models/api-models';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.css'],
})
export class RegisterComponent {
  readonly UserRole = UserRole;

  user: RegisterPayload = {
    username: '',
    password: '',
    email: '',
    phoneNumber: '',
    role: UserRole.Bride,
  };

  isSubmitting = false;
  errorMessage = '';
  successMessage = '';

  constructor(private apiService: ApiService, private router: Router) {}

  register(): void {
    this.errorMessage = '';
    this.successMessage = '';
    this.isSubmitting = true;

    this.apiService.registerUser(this.user).subscribe({
      next: () => {
        this.isSubmitting = false;
        this.successMessage = 'Registration successful! Redirecting to login...';
        setTimeout(() => this.router.navigate(['/login']), 1000);
      },
      error: (err) => {
        this.isSubmitting = false;
        this.errorMessage = extractApiError(err, 'Registration failed');
      },
    });
  }
}
