import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService, extractApiError } from '../../services/api.service';
import {
  AdminOverview,
  Meeting,
  MeetingStatus,
  PaymentStatus,
  Proposal,
  ProposalStatus,
  User,
  meetingStatusLabel,
  proposalStatusLabel,
  userRoleLabel,
} from '../../models/api-models';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './admin-dashboard.component.html',
  styleUrls: ['./admin-dashboard.component.css'],
})
export class AdminDashboardComponent implements OnInit {
  readonly ProposalStatus = ProposalStatus;
  readonly MeetingStatus = MeetingStatus;
  readonly PaymentStatus = PaymentStatus;
  readonly roleLabel = userRoleLabel;
  readonly proposalLabel = proposalStatusLabel;
  readonly meetingLabel = meetingStatusLabel;

  overview: AdminOverview | null = null;
  candidates: User[] = [];
  memberUserId = '';
  memberProposals: Proposal[] = [];
  memberMeetings: Meeting[] = [];

  scheduleProposalId = '';
  scheduleDate = '';
  scheduleVenue = '';
  scheduleOnline = false;

  successProposalId = '';
  successBrideId = '';
  successGroomId = '';
  successFeeAmount: number | null = null;

  statusMessage = '';
  errorMessage = '';

  constructor(private apiService: ApiService) {}

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loadOverview();
    this.loadCandidates();
    this.loadAllWorkflow();
  }

  loadOverview(): void {
    this.apiService.getAdminOverview().subscribe({
      next: (res) => (this.overview = res),
      error: () => {
        // Ignore if transient
      },
    });
  }

  loadCandidates(): void {
    this.errorMessage = '';
    this.apiService.getUnverifiedUsers().subscribe({
      next: (users) => (this.candidates = users),
      error: (err) => (this.errorMessage = extractApiError(err, 'Failed to load unverified users')),
    });
  }

  loadAllWorkflow(): void {
    this.apiService.getAllProposals().subscribe({
      next: (res) => (this.memberProposals = res),
      error: () => {
        this.memberProposals = [];
      },
    });
    this.apiService.getAllMeetings().subscribe({
      next: (res) => (this.memberMeetings = res),
      error: () => {
        this.memberMeetings = [];
      },
    });
  }

  verify(userId: string): void {
    this.statusMessage = '';
    this.errorMessage = '';
    this.apiService.verifyUser(userId).subscribe({
      next: (msg) => {
        this.statusMessage = msg || 'User verified!';
        this.loadDashboard();
      },
      error: (err) => (this.errorMessage = extractApiError(err, 'Failed to verify user')),
    });
  }

  loadMemberWorkflow(): void {
    const id = this.memberUserId.trim();
    if (!id) {
      this.loadAllWorkflow();
      return;
    }

    this.errorMessage = '';
    this.apiService.getUserProposals(id).subscribe({
      next: (res) => (this.memberProposals = res),
      error: (err) => (this.errorMessage = extractApiError(err, 'Failed to load proposals')),
    });
    this.apiService.getUserMeetings(id).subscribe({
      next: (res) => (this.memberMeetings = res),
      error: () => {
        this.memberMeetings = [];
      },
    });
  }

  updateProposalStage(proposalId: string, status: ProposalStatus): void {
    this.statusMessage = '';
    this.errorMessage = '';
    this.apiService.updateProposalStatus(proposalId, status).subscribe({
      next: (msg) => {
        this.statusMessage = msg || 'Proposal status updated!';
        this.loadMemberWorkflow();
      },
      error: (err) => (this.errorMessage = extractApiError(err, 'Failed to update proposal status')),
    });
  }

  scheduleMeeting(): void {
    if (!this.scheduleProposalId.trim() || !this.scheduleDate) return;

    this.statusMessage = '';
    this.errorMessage = '';
    this.apiService
      .scheduleMeeting({
        proposalId: this.scheduleProposalId.trim(),
        meetingDate: new Date(this.scheduleDate).toISOString(),
        venue: this.scheduleVenue.trim() || undefined,
        isOnline: this.scheduleOnline,
      })
      .subscribe({
        next: () => {
          this.statusMessage = 'Meeting scheduled!';
          this.scheduleProposalId = '';
          this.scheduleDate = '';
          this.scheduleVenue = '';
          this.loadOverview();
          this.loadMemberWorkflow();
        },
        error: (err) => (this.errorMessage = extractApiError(err, 'Failed to schedule meeting')),
      });
  }

  updateMeetingStatus(meetingId: string, status: MeetingStatus): void {
    this.statusMessage = '';
    this.errorMessage = '';
    this.apiService.updateMeetingStatus(meetingId, status).subscribe({
      next: (msg) => {
        this.statusMessage = msg || 'Meeting status updated!';
        this.loadMemberWorkflow();
      },
      error: (err) => (this.errorMessage = extractApiError(err, 'Failed to update meeting status')),
    });
  }

  recordSuccess(): void {
    if (!this.successProposalId.trim() || !this.successBrideId.trim() || !this.successGroomId.trim()) return;

    this.statusMessage = '';
    this.errorMessage = '';
    this.apiService
      .recordMarriageSuccess({
        proposalId: this.successProposalId.trim(),
        brideId: this.successBrideId.trim(),
        groomId: this.successGroomId.trim(),
        successFeeAmount: this.successFeeAmount,
        successFeeStatus: PaymentStatus.Pending,
      })
      .subscribe({
        next: () => {
          this.statusMessage = 'Marriage success recorded!';
          this.successProposalId = '';
          this.successBrideId = '';
          this.successGroomId = '';
          this.successFeeAmount = null;
          this.loadOverview();
        },
        error: (err) => (this.errorMessage = extractApiError(err, 'Failed to record marriage success')),
      });
  }
}
