import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService, extractApiError } from '../../services/api.service';
import {
  Payment,
  PaymentStatus,
  PaymentType,
  paymentStatusLabel,
  paymentTypeLabel,
} from '../../models/api-models';

@Component({
  selector: 'app-admin-payments',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-payments.component.html',
  styleUrls: ['./admin-payments.component.css'],
})
export class AdminPaymentsComponent implements OnInit {
  readonly PaymentStatus = PaymentStatus;
  readonly PaymentType = PaymentType;
  readonly statusLabel = paymentStatusLabel;
  readonly typeLabel = paymentTypeLabel;

  lookupUserId = '';
  payments: Payment[] = [];
  transactionInputs: Record<string, string> = {};

  offlineAmount = 5000;
  offlineType = PaymentType.Cash;
  offlineFeeType = 'Registration';

  isLoading = false;
  statusMessage = '';
  errorMessage = '';

  constructor(private apiService: ApiService) {}

  ngOnInit(): void {
    this.loadAllPayments();
  }

  loadAllPayments(): void {
    this.lookupUserId = '';
    this.isLoading = true;
    this.errorMessage = '';
    this.apiService.getAllPayments().subscribe({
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

  loadUserPayments(): void {
    const userId = this.lookupUserId.trim();
    if (!userId) {
      this.loadAllPayments();
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';
    this.apiService.getUserPayments(userId).subscribe({
      next: (res) => {
        this.payments = res;
        this.isLoading = false;
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = extractApiError(err, 'Failed to load user payments');
      },
    });
  }

  recordOfflinePayment(): void {
    const userId = this.lookupUserId.trim();
    if (!userId || this.offlineAmount <= 0) return;

    this.statusMessage = '';
    this.errorMessage = '';
    this.apiService
      .processPayment({
        userId,
        amount: this.offlineAmount,
        type: this.offlineType,
        status: PaymentStatus.Paid,
        feeType: this.offlineFeeType,
      })
      .subscribe({
        next: () => {
          this.statusMessage = 'Offline payment recorded as Paid.';
          this.loadUserPayments();
        },
        error: (err) => (this.errorMessage = extractApiError(err, 'Failed to record payment')),
      });
  }

  updateStatus(paymentId: string, status: PaymentStatus): void {
    this.statusMessage = '';
    this.errorMessage = '';
    const transactionId = this.transactionInputs[paymentId]?.trim() || undefined;

    this.apiService.updatePaymentStatus({ paymentId, status, transactionId }).subscribe({
      next: (msg) => {
        this.statusMessage = msg || 'Payment status updated!';
        if (this.lookupUserId.trim()) {
          this.loadUserPayments();
        } else {
          this.loadAllPayments();
        }
      },
      error: (err) => (this.errorMessage = extractApiError(err, 'Failed to update payment status')),
    });
  }

  downloadReceipt(paymentId: string): void {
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
      error: (err) => (this.errorMessage = extractApiError(err, 'Failed to download receipt')),
    });
  }

  statusClass(payment: Payment): string {
    return 'status-' + this.statusLabel(payment.status).toLowerCase();
  }
}
