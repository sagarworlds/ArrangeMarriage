import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { ApiService, extractApiError } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { Profile, maritalStatusLabel } from '../../models/api-models';

@Component({
  selector: 'app-matches',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './matches.component.html',
  styleUrls: ['./matches.component.css'],
})
export class MatchesComponent implements OnInit {
  readonly maritalLabel = maritalStatusLabel;

  matches: Profile[] = [];
  sentReceiverIds = new Set<string>();
  proposalNotes: Record<string, string> = {};
  isLoading = false;
  sendingToId: string | null = null;
  statusMessage = '';
  errorMessage = '';

  constructor(private apiService: ApiService, private authService: AuthService) {}

  ngOnInit(): void {
    this.loadMatches();
  }

  loadMatches(): void {
    const userId = this.authService.getUserId();
    if (!userId) return;

    this.isLoading = true;
    this.errorMessage = '';

    this.apiService.getUserProposals(userId).subscribe({
      next: (proposals) => {
        this.sentReceiverIds = new Set(
          proposals
            .filter((p) => p.senderId.toLowerCase() === userId.toLowerCase())
            .map((p) => p.receiverId.toLowerCase())
        );
      },
      error: () => {
        // Non-blocking: matches can still render
      },
    });

    this.apiService.searchMatches(userId).subscribe({
      next: (res) => {
        this.matches = res;
        this.isLoading = false;
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = extractApiError(err, 'Failed to load matches');
      },
    });
  }

  hasSentProposal(receiverId: string): boolean {
    return this.sentReceiverIds.has(receiverId.toLowerCase());
  }

  sendProposal(receiverId: string): void {
    const senderId = this.authService.getUserId();
    if (!senderId) return;

    this.statusMessage = '';
    this.errorMessage = '';
    this.sendingToId = receiverId;

    const notes = this.proposalNotes[receiverId]?.trim() || 'I am interested in your profile!';
    this.apiService.sendProposal({ senderId, receiverId, notes }).subscribe({
      next: () => {
        this.sendingToId = null;
        this.sentReceiverIds.add(receiverId.toLowerCase());
        this.statusMessage = 'Proposal sent successfully!';
      },
      error: (err) => {
        this.sendingToId = null;
        this.errorMessage = extractApiError(err, 'Failed to send proposal');
      },
    });
  }
}
