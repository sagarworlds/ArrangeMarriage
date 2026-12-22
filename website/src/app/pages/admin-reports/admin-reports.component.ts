import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { ApiService, extractApiError } from '../../services/api.service';
import {
  AdminOverview,
  PaymentStatus,
  ProposalStatus,
} from '../../models/api-models';

@Component({
  selector: 'app-admin-reports',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-reports.component.html',
  styleUrls: ['./admin-reports.component.css'],
})
export class AdminReportsComponent implements OnInit {
  overview: AdminOverview | null = null;

  memberUserId = '';
  memberSummary: {
    proposalsTotal: number;
    proposalsAcceptedOrLater: number;
    meetingsTotal: number;
    paidTotal: number;
    pendingTotal: number;
  } | null = null;

  isLoading = false;
  errorMessage = '';

  constructor(private apiService: ApiService) {}

  ngOnInit(): void {
    this.loadPlatformSnapshot();
  }

  loadPlatformSnapshot(): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.apiService.getAdminOverview().subscribe({
      next: (res) => {
        this.overview = res;
        this.isLoading = false;
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = extractApiError(err, 'Failed to load business overview');
      },
    });
  }

  loadMemberReport(): void {
    const id = this.memberUserId.trim();
    if (!id) return;

    this.errorMessage = '';
    forkJoin({
      proposals: this.apiService.getUserProposals(id),
      meetings: this.apiService.getUserMeetings(id),
      payments: this.apiService.getUserPayments(id),
    }).subscribe({
      next: ({ proposals, meetings, payments }) => {
        const paidTotal = payments
          .filter((p) => p.status === PaymentStatus.Paid)
          .reduce((sum, p) => sum + p.amount, 0);
        const pendingTotal = payments
          .filter((p) => p.status === PaymentStatus.Pending || p.status === PaymentStatus.Overdue)
          .reduce((sum, p) => sum + p.amount, 0);
        const acceptedOrLater = proposals.filter(
          (p) =>
            p.status === ProposalStatus.Accepted ||
            p.status === ProposalStatus.MeetingArranged ||
            p.status === ProposalStatus.Finalized
        ).length;

        this.memberSummary = {
          proposalsTotal: proposals.length,
          proposalsAcceptedOrLater: acceptedOrLater,
          meetingsTotal: meetings.length,
          paidTotal,
          pendingTotal,
        };
      },
      error: (err) => {
        this.memberSummary = null;
        this.errorMessage = extractApiError(err, 'Failed to generate member report');
      },
    });
  }
}
