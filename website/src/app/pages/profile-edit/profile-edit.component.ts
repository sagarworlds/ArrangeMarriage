import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService, extractApiError } from '../../services/api.service';
import { AuthService } from '../../services/auth.service';
import { FamilyDetail, MaritalStatus, MemberDocument, PartnerPreference, Profile } from '../../models/api-models';

@Component({
  selector: 'app-profile-edit',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './profile-edit.component.html',
  styleUrls: ['./profile-edit.component.css'],
})
export class ProfileEditComponent implements OnInit {
  readonly MaritalStatus = MaritalStatus;

  hasExistingProfile = false;
  isLoading = false;
  isSavingProfile = false;
  isSavingFamily = false;
  isSavingPreferences = false;
  isUploadingDoc = false;
  documents: MemberDocument[] = [];
  newDocType = 'Aadhaar';
  newDocUrl = '';
  statusMessage = '';
  errorMessage = '';

  profile: Profile = {
    profileId: '',
    userId: '',
    fullName: '',
    gender: 'Female',
    dob: '',
    heightCm: null,
    weightKg: null,
    religion: '',
    casteCommunity: '',
    motherTongue: '',
    maritalStatus: MaritalStatus.NeverMarried,
    education: '',
    occupation: '',
    annualIncome: null,
    address: '',
    city: '',
    state: '',
    country: '',
    smoking: false,
    drinking: false,
    diet: '',
    hobbies: '',
  };

  family: FamilyDetail = {
    profileId: '',
    fatherName: '',
    motherName: '',
    siblingsCount: 0,
    familyType: 'Nuclear',
    familyBusiness: '',
  };

  preferences: PartnerPreference = {
    profileId: '',
    minAge: 21,
    maxAge: 35,
    minHeightCm: null,
    maxHeightCm: null,
    preferredEducation: '',
    preferredReligion: '',
    preferredCaste: '',
    preferredLocation: '',
    minIncome: null,
  };

  constructor(private apiService: ApiService, private authService: AuthService) {}

  ngOnInit(): void {
    const userId = this.authService.getUserId();
    if (!userId) return;
    this.profile.userId = userId;
    this.loadProfile(userId);
    this.loadDocuments(userId);
  }

  loadDocuments(userId: string): void {
    this.apiService.getUserDocuments(userId).subscribe({
      next: (docs) => (this.documents = docs),
      error: () => {
        // Ignore if none
      },
    });
  }

  loadProfile(userId: string): void {
    this.isLoading = true;
    this.errorMessage = '';
    this.apiService.getProfile(userId).subscribe({
      next: (res) => {
        this.hasExistingProfile = true;
        this.profile = {
          ...res,
          dob: res.dob ? res.dob.slice(0, 10) : '',
        };
        if (res.profileId) {
          this.family.profileId = res.profileId;
          this.preferences.profileId = res.profileId;
          this.loadFamilyAndPreferences(res.profileId);
        }
        this.isLoading = false;
      },
      error: (err) => {
        this.isLoading = false;
        if (err.status === 404) {
          this.hasExistingProfile = false;
        } else {
          this.errorMessage = extractApiError(err, 'Failed to load profile');
        }
      },
    });
  }

  private loadFamilyAndPreferences(profileId: string): void {
    this.apiService.getFamilyDetails(profileId).subscribe({
      next: (detail) => (this.family = detail),
      error: () => {
        // Section may not be saved yet
      },
    });
    this.apiService.getPreferences(profileId).subscribe({
      next: (pref) => (this.preferences = pref),
      error: () => {
        // Section may not be saved yet
      },
    });
  }

  saveProfile(): void {
    const userId = this.authService.getUserId();
    if (!userId) return;

    this.statusMessage = '';
    this.errorMessage = '';
    this.isSavingProfile = true;

    const payload: Profile = {
      ...this.profile,
      userId,
      dob: this.profile.dob ? `${this.profile.dob.slice(0, 10)}T00:00:00Z` : '',
    };

    if (this.hasExistingProfile) {
      this.apiService.updateProfile(payload).subscribe({
        next: (msg) => {
          this.isSavingProfile = false;
          this.statusMessage = msg || 'Profile updated successfully!';
        },
        error: (err) => {
          this.isSavingProfile = false;
          this.errorMessage = extractApiError(err, 'Could not update profile');
        },
      });
    } else {
      this.apiService.createProfile(payload).subscribe({
        next: (created) => {
          this.isSavingProfile = false;
          this.hasExistingProfile = true;
          this.profile = {
            ...created,
            dob: created.dob ? created.dob.slice(0, 10) : '',
          };
          if (created.profileId) {
            this.family.profileId = created.profileId;
            this.preferences.profileId = created.profileId;
          }
          this.statusMessage = 'Profile created successfully! You can now add family details and partner preferences.';
        },
        error: (err) => {
          this.isSavingProfile = false;
          this.errorMessage = extractApiError(err, 'Could not create profile');
        },
      });
    }
  }

  saveFamily(): void {
    if (!this.profile.profileId) {
      this.errorMessage = 'Please save your basic profile first.';
      return;
    }

    this.statusMessage = '';
    this.errorMessage = '';
    this.isSavingFamily = true;

    this.apiService.updateFamilyDetails({ ...this.family, profileId: this.profile.profileId }).subscribe({
      next: (msg) => {
        this.isSavingFamily = false;
        this.statusMessage = msg || 'Family details updated successfully!';
      },
      error: (err) => {
        this.isSavingFamily = false;
        this.errorMessage = extractApiError(err, 'Could not update family details');
      },
    });
  }

  savePreferences(): void {
    if (!this.profile.profileId) {
      this.errorMessage = 'Please save your basic profile first.';
      return;
    }

    this.statusMessage = '';
    this.errorMessage = '';
    this.isSavingPreferences = true;

    const cleanPref: PartnerPreference = {
      profileId: this.profile.profileId,
      minAge: this.preferences.minAge ?? null,
      maxAge: this.preferences.maxAge ?? null,
      minHeightCm: this.preferences.minHeightCm ?? null,
      maxHeightCm: this.preferences.maxHeightCm ?? null,
      preferredEducation: this.preferences.preferredEducation?.trim() || null,
      preferredReligion: this.preferences.preferredReligion?.trim() || null,
      preferredCaste: this.preferences.preferredCaste?.trim() || null,
      preferredLocation: this.preferences.preferredLocation?.trim() || null,
      minIncome: this.preferences.minIncome ?? null,
    };

    this.apiService.updatePreferences(cleanPref).subscribe({
      next: (msg) => {
        this.isSavingPreferences = false;
        this.statusMessage = msg || 'Partner preferences saved! Match search will use these criteria.';
      },
      error: (err) => {
        this.isSavingPreferences = false;
        this.errorMessage = extractApiError(err, 'Could not update partner preferences');
      },
    });
  }

  uploadDocument(): void {
    const userId = this.authService.getUserId();
    if (!userId || !this.newDocUrl.trim()) return;

    this.statusMessage = '';
    this.errorMessage = '';
    this.isUploadingDoc = true;

    this.apiService
      .uploadDocument({
        userId,
        documentType: this.newDocType,
        fileUrl: this.newDocUrl.trim(),
      })
      .subscribe({
        next: (doc) => {
          this.isUploadingDoc = false;
          this.documents = [doc, ...this.documents];
          this.newDocUrl = '';
          this.statusMessage = 'Document submitted for verification.';
        },
        error: (err) => {
          this.isUploadingDoc = false;
          this.errorMessage = extractApiError(err, 'Failed to submit document');
        },
      });
  }
}
