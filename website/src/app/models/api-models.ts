export enum UserRole {
  Admin = 0,
  Bride = 1,
  Groom = 2,
  Staff = 3,
  Family = 4,
}

export enum MaritalStatus {
  NeverMarried = 0,
  Divorced = 1,
  Widowed = 2,
  AwaitingDivorce = 3,
}

export enum ProposalStatus {
  Sent = 0,
  Viewed = 1,
  Accepted = 2,
  Rejected = 3,
  MeetingArranged = 4,
  Finalized = 5,
}

export enum PaymentType {
  UPI = 0,
  Card = 1,
  NetBanking = 2,
  Cash = 3,
}

export enum PaymentStatus {
  Paid = 0,
  Pending = 1,
  Overdue = 2,
  Refunded = 3,
}

export enum MeetingStatus {
  Scheduled = 0,
  Completed = 1,
  Cancelled = 2,
}

export interface User {
  userId: string;
  username: string;
  email: string;
  phoneNumber: string;
  role: UserRole;
  isVerified: boolean;
  createdAt?: string;
}

export interface RegisterPayload {
  username: string;
  email: string;
  phoneNumber: string;
  password: string;
  role: UserRole;
}

export interface LoginPayload {
  email: string;
  password: string;
}

export interface LoginResponse {
  token: string;
  user: User;
}

export interface Profile {
  profileId?: string;
  userId: string;
  fullName: string;
  gender: string;
  dob: string;
  heightCm?: number | null;
  weightKg?: number | null;
  religion?: string | null;
  casteCommunity?: string | null;
  motherTongue?: string | null;
  maritalStatus: MaritalStatus;
  education?: string | null;
  occupation?: string | null;
  annualIncome?: number | null;
  address?: string | null;
  city?: string | null;
  state?: string | null;
  country?: string | null;
  smoking: boolean;
  drinking: boolean;
  diet?: string | null;
  hobbies?: string | null;
  matchScore?: number | null;
  horoscopeMatchScore?: number | null;
}

export interface FamilyDetail {
  profileId: string;
  fatherName?: string | null;
  motherName?: string | null;
  siblingsCount?: number | null;
  familyType?: string | null;
  familyBusiness?: string | null;
}

export interface PartnerPreference {
  profileId: string;
  minAge?: number | null;
  maxAge?: number | null;
  minHeightCm?: number | null;
  maxHeightCm?: number | null;
  preferredEducation?: string | null;
  preferredReligion?: string | null;
  preferredCaste?: string | null;
  preferredLocation?: string | null;
  minIncome?: number | null;
}

export interface Proposal {
  proposalId: string;
  senderId: string;
  receiverId: string;
  status: ProposalStatus;
  matchScore?: number | null;
  notes?: string | null;
  createdAt?: string;
  updatedAt?: string;
}

export interface Payment {
  paymentId: string;
  userId: string;
  amount: number;
  type: PaymentType;
  status: PaymentStatus;
  transactionId?: string | null;
  feeType?: string | null;
  paymentDate?: string | null;
  createdAt?: string;
}

export interface CreatePaymentPayload {
  userId: string;
  amount: number;
  type: PaymentType;
  feeType: string;
  status?: PaymentStatus;
  transactionId?: string | null;
}

export interface PaymentIntentResponse {
  clientSecret: string;
  amount: number;
  status: string;
}

export interface Meeting {
  meetingId: string;
  proposalId: string;
  proposal?: Proposal;
  meetingDate: string;
  venue?: string | null;
  isOnline: boolean;
  status: MeetingStatus;
  createdAt?: string;
}

export interface MeetingFeedbackPayload {
  meetingId: string;
  userId: string;
  rating: number;
  comments?: string;
}

export interface ChatMessage {
  messageId: string;
  senderId: string;
  receiverId: string;
  content: string;
  createdAt: string;
}

export interface MarriageSuccessPayload {
  brideId: string;
  groomId: string;
  proposalId: string;
  engagementDate?: string | null;
  marriageDate?: string | null;
  successFeeAmount?: number | null;
  successFeeStatus: PaymentStatus;
}

export interface MemberDocument {
  documentId: string;
  userId: string;
  documentType: string;
  fileUrl: string;
  isVerified: boolean;
  verifiedAt?: string | null;
  uploadedAt: string;
}

export interface MembershipPackage {
  packageId: string;
  name: string;
  description?: string | null;
  price: number;
  durationDays: number;
  featuresJson?: string | null;
  createdAt?: string;
}

export interface Subscription {
  subscriptionId: string;
  userId: string;
  packageId: string;
  package?: MembershipPackage | null;
  startDate: string;
  endDate: string;
  paymentStatus: string;
  createdAt?: string;
}

export interface AdminOverview {
  totalUsers: number;
  verifiedUsers: number;
  unverifiedUsers: number;
  totalProfiles: number;
  totalProposals: number;
  totalMeetings: number;
  successfulMarriages: number;
  totalRevenue: number;
  pendingPaymentsCount: number;
  activeSubscriptions: number;
  pendingDocumentsCount: number;
}

const USER_ROLE_LABELS: Record<number, string> = {
  [UserRole.Admin]: 'Admin',
  [UserRole.Bride]: 'Bride',
  [UserRole.Groom]: 'Groom',
  [UserRole.Staff]: 'Staff',
  [UserRole.Family]: 'Family',
};

const MARITAL_STATUS_LABELS: Record<number, string> = {
  [MaritalStatus.NeverMarried]: 'Never Married',
  [MaritalStatus.Divorced]: 'Divorced',
  [MaritalStatus.Widowed]: 'Widowed',
  [MaritalStatus.AwaitingDivorce]: 'Awaiting Divorce',
};

const PROPOSAL_STATUS_LABELS: Record<number, string> = {
  [ProposalStatus.Sent]: 'Sent',
  [ProposalStatus.Viewed]: 'Viewed',
  [ProposalStatus.Accepted]: 'Accepted',
  [ProposalStatus.Rejected]: 'Rejected',
  [ProposalStatus.MeetingArranged]: 'Meeting Arranged',
  [ProposalStatus.Finalized]: 'Finalized',
};

const PAYMENT_TYPE_LABELS: Record<number, string> = {
  [PaymentType.UPI]: 'UPI',
  [PaymentType.Card]: 'Card',
  [PaymentType.NetBanking]: 'NetBanking',
  [PaymentType.Cash]: 'Cash',
};

const PAYMENT_STATUS_LABELS: Record<number, string> = {
  [PaymentStatus.Paid]: 'Paid',
  [PaymentStatus.Pending]: 'Pending',
  [PaymentStatus.Overdue]: 'Overdue',
  [PaymentStatus.Refunded]: 'Refunded',
};

const MEETING_STATUS_LABELS: Record<number, string> = {
  [MeetingStatus.Scheduled]: 'Scheduled',
  [MeetingStatus.Completed]: 'Completed',
  [MeetingStatus.Cancelled]: 'Cancelled',
};

function labelFromMap(map: Record<number, string>, value: number | string | undefined | null, fallback = 'Unknown'): string {
  if (typeof value === 'string') return value;
  if (typeof value === 'number' && value in map) return map[value];
  return fallback;
}

export function userRoleLabel(role: UserRole | string | undefined | null): string {
  return labelFromMap(USER_ROLE_LABELS, role);
}

export function maritalStatusLabel(status: MaritalStatus | string | undefined | null): string {
  return labelFromMap(MARITAL_STATUS_LABELS, status);
}

export function proposalStatusLabel(status: ProposalStatus | string | undefined | null): string {
  return labelFromMap(PROPOSAL_STATUS_LABELS, status);
}

export function paymentTypeLabel(type: PaymentType | string | undefined | null): string {
  return labelFromMap(PAYMENT_TYPE_LABELS, type);
}

export function paymentStatusLabel(status: PaymentStatus | string | undefined | null): string {
  return labelFromMap(PAYMENT_STATUS_LABELS, status);
}

export function meetingStatusLabel(status: MeetingStatus | string | undefined | null): string {
  return labelFromMap(MEETING_STATUS_LABELS, status);
}

export function isStaffRole(role: UserRole | string | undefined | null): boolean {
  return role === UserRole.Admin || role === UserRole.Staff || role === 'Admin' || role === 'Staff';
}
