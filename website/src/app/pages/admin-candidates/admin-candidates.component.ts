import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService, extractApiError } from '../../services/api.service';
import { MemberDocument, Profile, User, userRoleLabel } from '../../models/api-models';

@Component({
  selector: 'app-admin-candidates',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin-candidates.component.html',
  styleUrls: ['./admin-candidates.component.css'],
})
export class AdminCandidatesComponent implements OnInit {
  readonly roleLabel = userRoleLabel;

  candidates: User[] = [];
  pendingDocs: MemberDocument[] = [];
  showOnlyUnverified = false;
  lookupUserId = '';
  inspectedUser: User | null = null;
  inspectedProfile: Profile | null = null;
  isLoading = false;
  statusMessage = '';
  errorMessage = '';

  constructor(private apiService: ApiService) {}

  ngOnInit(): void {
    this.loadCandidates();
    this.loadPendingDocuments();
  }

  loadCandidates(): void {
    this.isLoading = true;
    this.errorMessage = '';
    const obs = this.showOnlyUnverified
      ? this.apiService.getUnverifiedUsers()
      : this.apiService.getAllUsers();

    obs.subscribe({
      next: (res) => {
        this.candidates = res;
        this.isLoading = false;
      },
      error: (err) => {
        this.isLoading = false;
        this.errorMessage = extractApiError(err, 'Failed to load candidates');
      },
    });
  }

  loadPendingDocuments(): void {
    this.apiService.getPendingDocuments().subscribe({
      next: (docs) => (this.pendingDocs = docs),
      error: () => {
        // Non-blocking
      },
    });
  }

  verifyCandidate(userId: string): void {
    this.statusMessage = '';
    this.errorMessage = '';
    this.apiService.verifyUser(userId).subscribe({
      next: (msg) => {
        this.statusMessage = msg || 'User verified successfully';
        if (this.inspectedUser?.userId === userId) {
          this.inspectedUser = { ...this.inspectedUser, isVerified: true };
        }
        this.loadCandidates();
      },
      error: (err) => {
        this.errorMessage = extractApiError(err, 'Verification failed');
      },
    });
  }

  verifyDoc(documentId: string): void {
    this.statusMessage = '';
    this.errorMessage = '';
    this.apiService.verifyDocument(documentId).subscribe({
      next: (msg) => {
        this.statusMessage = msg || 'Document verified!';
        this.loadPendingDocuments();
      },
      error: (err) => {
        this.errorMessage = extractApiError(err, 'Document verification failed');
      },
    });
  }

  inspectUser(userId?: string): void {
    const id = (userId ?? this.lookupUserId).trim();
    if (!id) return;

    this.lookupUserId = id;
    this.errorMessage = '';
    this.inspectedUser = null;
    this.inspectedProfile = null;

    this.apiService.getUser(id).subscribe({
      next: (user) => {
        this.inspectedUser = user;
        this.apiService.getProfile(id).subscribe({
          next: (profile) => (this.inspectedProfile = profile),
          error: () => {
            this.inspectedProfile = null;
          },
        });
      },
      error: (err) => {
        this.errorMessage = extractApiError(err, 'User not found');
      },
    });
  }
}
