import { Injectable } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';
import {
  AdminOverview,
  ChatMessage,
  CreatePaymentPayload,
  FamilyDetail,
  LoginPayload,
  LoginResponse,
  MarriageSuccessPayload,
  Meeting,
  MeetingFeedbackPayload,
  MeetingStatus,
  MemberDocument,
  MembershipPackage,
  PartnerPreference,
  Payment,
  PaymentIntentResponse,
  PaymentStatus,
  Profile,
  Proposal,
  ProposalStatus,
  RegisterPayload,
  Subscription,
  User,
} from '../models/api-models';

export function extractApiError(err: unknown, fallback = 'Request failed'): string {
  if (err instanceof HttpErrorResponse) {
    if (typeof err.error === 'string' && err.error.trim().length > 0) {
      return err.error;
    }
    if (err.error && typeof err.error === 'object') {
      const problem = err.error as { title?: string; detail?: string; errors?: Record<string, string[]> };
      if (problem.errors) {
        const messages = Object.values(problem.errors).flat();
        if (messages.length > 0) return messages.join(' ');
      }
      if (problem.detail) return problem.detail;
      if (problem.title) return problem.title;
    }
    if (err.status === 0) {
      return 'Unable to reach the backend server. Please verify the API is running.';
    }
    if (err.message) return err.message;
  }
  return fallback;
}

@Injectable({
  providedIn: 'root',
})
export class ApiService {
  private readonly baseUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  // User & Authentication endpoints
  registerUser(payload: RegisterPayload): Observable<User> {
    return this.http.post<User>(`${this.baseUrl}/user/register`, payload);
  }

  login(credentials: LoginPayload): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.baseUrl}/user/login`, credentials);
  }

  getUser(id: string): Observable<User> {
    return this.http.get<User>(`${this.baseUrl}/user/${id}`);
  }

  getUnverifiedUsers(): Observable<User[]> {
    return this.http.get<User[]>(`${this.baseUrl}/user/unverified`);
  }

  verifyUser(userId: string): Observable<string> {
    return this.http.put(`${this.baseUrl}/user/verify/${userId}`, {}, { responseType: 'text' });
  }

  // Profile, Family & Preference endpoints
  createProfile(profile: Profile): Observable<Profile> {
    return this.http.post<Profile>(`${this.baseUrl}/profile`, profile);
  }

  getProfile(userId: string): Observable<Profile> {
    return this.http.get<Profile>(`${this.baseUrl}/profile/user/${userId}`);
  }

  updateProfile(profile: Profile): Observable<string> {
    return this.http.put(`${this.baseUrl}/profile`, profile, { responseType: 'text' });
  }

  updateFamilyDetails(detail: FamilyDetail): Observable<string> {
    return this.http.put(`${this.baseUrl}/profile/family`, detail, { responseType: 'text' });
  }

  getFamilyDetails(profileId: string): Observable<FamilyDetail> {
    return this.http.get<FamilyDetail>(`${this.baseUrl}/profile/family/${profileId}`);
  }

  updatePreferences(preference: PartnerPreference): Observable<string> {
    return this.http.put(`${this.baseUrl}/profile/preferences`, preference, { responseType: 'text' });
  }

  getPreferences(profileId: string): Observable<PartnerPreference> {
    return this.http.get<PartnerPreference>(`${this.baseUrl}/profile/preferences/${profileId}`);
  }

  // Matchmaking & Proposal endpoints
  searchMatches(userId: string): Observable<Profile[]> {
    return this.http.get<Profile[]>(`${this.baseUrl}/matchmaking/search/${userId}`);
  }

  sendProposal(proposal: { senderId: string; receiverId: string; notes?: string }): Observable<Proposal> {
    return this.http.post<Proposal>(`${this.baseUrl}/matchmaking/propose`, proposal);
  }

  updateProposalStatus(proposalId: string, status: ProposalStatus): Observable<string> {
    return this.http.put(`${this.baseUrl}/matchmaking/status`, { proposalId, status }, { responseType: 'text' });
  }

  getUserProposals(userId: string): Observable<Proposal[]> {
    return this.http.get<Proposal[]>(`${this.baseUrl}/matchmaking/user/${userId}`);
  }

  // Meeting & Success endpoints
  scheduleMeeting(meeting: {
    proposalId: string;
    meetingDate: string;
    venue?: string;
    isOnline: boolean;
  }): Observable<Meeting> {
    return this.http.post<Meeting>(`${this.baseUrl}/meeting/schedule`, meeting);
  }

  updateMeetingStatus(meetingId: string, status: MeetingStatus): Observable<string> {
    return this.http.put(`${this.baseUrl}/meeting/status`, { meetingId, status }, { responseType: 'text' });
  }

  addMeetingFeedback(feedback: MeetingFeedbackPayload): Observable<string> {
    return this.http.post(`${this.baseUrl}/meeting/feedback`, feedback, { responseType: 'text' });
  }

  getUserMeetings(userId: string): Observable<Meeting[]> {
    return this.http.get<Meeting[]>(`${this.baseUrl}/meeting/user/${userId}`);
  }

  recordMarriageSuccess(payload: MarriageSuccessPayload): Observable<unknown> {
    return this.http.post(`${this.baseUrl}/meeting/success`, payload);
  }

  // Payment endpoints
  getUserPayments(userId: string): Observable<Payment[]> {
    return this.http.get<Payment[]>(`${this.baseUrl}/payment/user/${userId}`);
  }

  processPayment(payment: CreatePaymentPayload): Observable<Payment> {
    return this.http.post<Payment>(`${this.baseUrl}/payment/process`, payment);
  }

  createPaymentIntent(amount: number): Observable<PaymentIntentResponse> {
    return this.http.post<PaymentIntentResponse>(`${this.baseUrl}/payment/create-intent`, { amount });
  }

  updatePaymentStatus(update: {
    paymentId: string;
    status: PaymentStatus;
    transactionId?: string | null;
  }): Observable<string> {
    return this.http.put(`${this.baseUrl}/payment/status`, update, { responseType: 'text' });
  }

  downloadReceipt(paymentId: string): Observable<Blob> {
    return this.http.get(`${this.baseUrl}/payment/receipt/${paymentId}`, {
      responseType: 'blob',
    });
  }

  // Chat history endpoint
  getChatHistory(userA: string, userB: string): Observable<ChatMessage[]> {
    return this.http.get<ChatMessage[]>(`${this.baseUrl}/message/history/${userA}/${userB}`);
  }

  // Document endpoints
  uploadDocument(doc: { userId: string; documentType: string; fileUrl: string }): Observable<MemberDocument> {
    return this.http.post<MemberDocument>(`${this.baseUrl}/document`, doc);
  }

  getUserDocuments(userId: string): Observable<MemberDocument[]> {
    return this.http.get<MemberDocument[]>(`${this.baseUrl}/document/user/${userId}`);
  }

  getPendingDocuments(): Observable<MemberDocument[]> {
    return this.http.get<MemberDocument[]>(`${this.baseUrl}/document/pending`);
  }

  verifyDocument(documentId: string): Observable<string> {
    return this.http.put(`${this.baseUrl}/document/verify/${documentId}`, {}, { responseType: 'text' });
  }

  // Membership & subscription endpoints
  getMembershipPackages(): Observable<MembershipPackage[]> {
    return this.http.get<MembershipPackage[]>(`${this.baseUrl}/membership/packages`);
  }

  createMembershipPackage(pkg: {
    name: string;
    description?: string;
    price: number;
    durationDays: number;
  }): Observable<MembershipPackage> {
    return this.http.post<MembershipPackage>(`${this.baseUrl}/membership/packages`, pkg);
  }

  subscribeToPackage(payload: { userId: string; packageId: string; paymentStatus?: string }): Observable<Subscription> {
    return this.http.post<Subscription>(`${this.baseUrl}/membership/subscribe`, payload);
  }

  getUserSubscriptions(userId: string): Observable<Subscription[]> {
    return this.http.get<Subscription[]>(`${this.baseUrl}/membership/subscriptions/${userId}`);
  }

  updateSubscriptionStatus(subscriptionId: string, paymentStatus: string): Observable<string> {
    return this.http.put(
      `${this.baseUrl}/membership/subscriptions/${subscriptionId}/status`,
      { paymentStatus },
      { responseType: 'text' }
    );
  }

  // Admin endpoints
  getAdminOverview(): Observable<AdminOverview> {
    return this.http.get<AdminOverview>(`${this.baseUrl}/admin/overview`);
  }

  getAllUsers(): Observable<User[]> {
    return this.http.get<User[]>(`${this.baseUrl}/admin/users`);
  }

  getAllPayments(): Observable<Payment[]> {
    return this.http.get<Payment[]>(`${this.baseUrl}/admin/payments`);
  }

  getAllProposals(): Observable<Proposal[]> {
    return this.http.get<Proposal[]>(`${this.baseUrl}/admin/proposals`);
  }

  getAllMeetings(): Observable<Meeting[]> {
    return this.http.get<Meeting[]>(`${this.baseUrl}/admin/meetings`);
  }
}
