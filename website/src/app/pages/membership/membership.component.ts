import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ApiService, extractApiError } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { MembershipPackage, Subscription } from '../../models/api-models';

@Component({
  selector: 'app-membership',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './membership.component.html',
  styleUrls: ['./membership.component.css'],
})
export class MembershipComponent implements OnInit {
  packages: MembershipPackage[] = [];
  subscriptions: Subscription[] = [];
  isLoading = false;
  statusMessage = '';
  errorMessage = '';

  constructor(private apiService: ApiService, public authService: AuthService) {}

  ngOnInit(): void {
    this.loadPackages();
    const userId = this.authService.getUserId();
    if (userId) {
      this.loadSubscriptions(userId);
    }
  }

  loadPackages(): void {
    this.isLoading = true;
    this.apiService.getMembershipPackages().subscribe({
      next: (res) => {
        this.packages = res;
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
      },
    });
  }

  loadSubscriptions(userId: string): void {
    this.apiService.getUserSubscriptions(userId).subscribe({
      next: (res) => (this.subscriptions = res),
      error: () => {
        // Ignore if none
      },
    });
  }

  subscribe(packageId: string): void {
    const userId = this.authService.getUserId();
    if (!userId) return;

    this.statusMessage = '';
    this.errorMessage = '';
    this.apiService.subscribeToPackage({ userId, packageId }).subscribe({
      next: (sub) => {
        this.statusMessage = `Subscription created (${sub.paymentStatus}). Complete payment or contact staff to activate.`;
        this.loadSubscriptions(userId);
      },
      error: (err) => {
        this.errorMessage = extractApiError(err, 'Failed to create subscription');
      },
    });
  }
}
