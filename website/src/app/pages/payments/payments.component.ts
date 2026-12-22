import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService, extractApiError } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import {
  Payment,
  PaymentType,
  paymentStatusLabel,
  paymentTypeLabel,
} from '../../models/api-models';

@Component({
  selector: 'app-payments',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './payments.component.html',
  styleUrls: ['./payments.component.css'],
})
export class PaymentsComponent implements OnInit {
  readonly PaymentType = PaymentType;
  readonly statusLabel = paymentStatusLabel;
  readonly typeLabel = paymentTypeLabel;

  payments: Payment[] = [];
  selectedFeeType = 'Premium Membership';
  amount = 15000;
  selectedPaymentType = PaymentType.UPI;
  isLoading = false;
  isProcessing = false;
  statusMessage = '';
  errorMessage = '';

  constructor(private apiService: ApiService, private authService: AuthService) {}

  ngOnInit(): void {
    this.loadPayments();
  }

  onPlanChange(): void {
    if (this.selectedFeeType === 'Basic Membership') this.amount = 5000;
    else if (this.selectedFeeType === 'Premium Membership') this.amount = 15000;
    else if (this.selectedFeeType === 'VIP Membership') this.amount = 50000;
  }

  loadPayments(): void {
    const userId = this.authService.getUserId();
    if (!userId) return;

    this.isLoading = true;
    this.apiService.getUserPayments(userId).subscribe({
      next: (res) => {
        this.payments = res;
        this.isLoading = false;
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = extractApiError(err, 'Failed to load payments');
      },
    });
  }

  makePayment(): void {
    const userId = this.authService.getUserId();
    if (!userId || this.amount <= 0) return;

    this.statusMessage = '';
    this.errorMessage = '';
    this.isProcessing = true;

    this.apiService.createPaymentIntent(this.amount).subscribe({
      next: (intent) => {
        this.apiService
          .processPayment({
            userId,
            amount: this.amount,
            type: this.selectedPaymentType,
            feeType: this.selectedFeeType,
          })
          .subscribe({
            next: (created) => {
              this.isProcessing = false;
              this.statusMessage = `Payment submitted (${this.statusLabel(created.status)}). Intent: ${intent.clientSecret}. Staff or payment-gateway confirmation marks it Paid.`;
              this.loadPayments();
            },
            error: (err) => {
              this.isProcessing = false;
              this.errorMessage = extractApiError(err, 'Payment failed');
            },
          });
      },
      error: (err) => {
        this.isProcessing = false;
        this.errorMessage = extractApiError(err, 'Failed to initialize payment');
      },
    });
  }

  statusClass(payment: Payment): string {
    return 'status-' + this.statusLabel(payment.status).toLowerCase();
  }

  downloadReceipt(paymentId: string): void {
    this.errorMessage = '';
    this.apiService.downloadReceipt(paymentId).subscribe({
      next: (blob) => {
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = `receipt_${paymentId}.pdf`;
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        window.URL.revokeObjectURL(url);
      },
      error: (err) => {
        this.errorMessage = extractApiError(err, 'Failed to download receipt');
      },
    });
  }
}
