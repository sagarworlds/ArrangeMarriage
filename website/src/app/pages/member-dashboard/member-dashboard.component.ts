import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService, extractApiError } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import {
  Meeting,
  Profile,
  Proposal,
  ProposalStatus,
  meetingStatusLabel,
  proposalStatusLabel,
} from '../../models/api-models';

@Component({
  selector: 'app-member-dashboard',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './member-dashboard.component.html',
  styleUrls: ['./member-dashboard.component.css'],
})
export class MemberDashboardComponent implements OnInit {
  readonly ProposalStatus = ProposalStatus;
  readonly proposalLabel = proposalStatusLabel;
  readonly meetingLabel = meetingStatusLabel;

  userId = '';
  userProfile?: Profile;
  matches: Profile[] = [];
  proposals: Proposal[] = [];
  meetings: Meeting[] = [];
  feedbackRatings: Record<string, number> = {};
  feedbackComments: Record<string, string> = {};
  statusMessage = '';
  errorMessage = '';

  constructor(private apiService: ApiService, public authService: AuthService) {}

  get proposalsSent(): Proposal[] {
    return this.proposals.filter((p) => p.senderId.toLowerCase() === this.userId.toLowerCase());
  }

  get proposalsReceived(): Proposal[] {
    return this.proposals.filter((p) => p.receiverId.toLowerCase() === this.userId.toLowerCase());
  }

  ngOnInit(): void {
    const id = this.authService.getUserId();
    if (!id) return;
    this.userId = id;
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.errorMessage = '';
    this.apiService.getProfile(this.userId).subscribe({
      next: (profile) => (this.userProfile = profile),
      error: () => {
        // User may not have created a profile yet
      },
    });

    this.apiService.getUserProposals(this.userId).subscribe({
      next: (proposals) => (this.proposals = proposals),
      error: (err) => (this.errorMessage = extractApiError(err, 'Failed to load proposals')),
    });

    this.apiService.getUserMeetings(this.userId).subscribe({
      next: (meetings) => {
        this.meetings = meetings;
        for (const m of meetings) {
          if (this.feedbackRatings[m.meetingId] == null) {
            this.feedbackRatings[m.meetingId] = 5;
          }
        }
      },
      error: () => {
        // Ignore if no meetings yet
      },
    });

    this.searchMatches();
  }

  searchMatches(): void {
    if (!this.userId) return;
    this.apiService.searchMatches(this.userId).subscribe({
      next: (res) => (this.matches = res),
      error: (err) => (this.errorMessage = extractApiError(err, 'Failed to load matches')),
    });
  }

  sendProposal(receiverId: string): void {
    this.statusMessage = '';
    this.errorMessage = '';
    this.apiService
      .sendProposal({ senderId: this.userId, receiverId, notes: 'I am interested' })
      .subscribe({
        next: (created) => {
          this.proposals = [...this.proposals, created];
          this.statusMessage = 'Proposal sent!';
        },
        error: (err) => (this.errorMessage = extractApiError(err, 'Failed to send proposal')),
      });
  }

  canRespond(proposal: Proposal): boolean {
    const isReceiver = proposal.receiverId.toLowerCase() === this.userId.toLowerCase();
    return (
      isReceiver &&
      proposal.status !== ProposalStatus.MeetingArranged &&
      proposal.status !== ProposalStatus.Finalized
    );
  }

  respondToProposal(proposal: Proposal, status: ProposalStatus): void {
    this.statusMessage = '';
    this.errorMessage = '';
    this.apiService.updateProposalStatus(proposal.proposalId, status).subscribe({
      next: (msg) => {
        proposal.status = status;
        this.statusMessage = msg || 'Proposal updated!';
      },
      error: (err) => (this.errorMessage = extractApiError(err, 'Could not update proposal')),
    });
  }

  submitFeedback(meetingId: string): void {
    this.statusMessage = '';
    this.errorMessage = '';
    const rating = Number(this.feedbackRatings[meetingId] ?? 5);
    const comments = this.feedbackComments[meetingId]?.trim() || '';

    this.apiService
      .addMeetingFeedback({
        meetingId,
        userId: this.userId,
        rating,
        comments,
      })
      .subscribe({
        next: (msg) => {
          this.statusMessage = msg || 'Feedback submitted!';
          this.feedbackComments[meetingId] = '';
        },
        error: (err) => (this.errorMessage = extractApiError(err, 'Could not submit feedback')),
      });
  }
}
