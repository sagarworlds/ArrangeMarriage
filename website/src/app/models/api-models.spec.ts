import { describe, expect, it } from 'vitest';
import {
  MaritalStatus,
  PaymentStatus,
  PaymentType,
  ProposalStatus,
  UserRole,
  isStaffRole,
  maritalStatusLabel,
  paymentStatusLabel,
  paymentTypeLabel,
  proposalStatusLabel,
  userRoleLabel,
} from './api-models';

describe('api-models enum helpers', () => {
  it('maps numeric UserRole enums and detects staff roles', () => {
    expect(userRoleLabel(UserRole.Admin)).toBe('Admin');
    expect(userRoleLabel(UserRole.Bride)).toBe('Bride');
    expect(userRoleLabel(UserRole.Staff)).toBe('Staff');
    expect(isStaffRole(UserRole.Admin)).toBe(true);
    expect(isStaffRole(UserRole.Staff)).toBe(true);
    expect(isStaffRole(UserRole.Bride)).toBe(false);
    expect(isStaffRole('Admin')).toBe(true);
  });

  it('maps payment, proposal, and marital status enums cleanly', () => {
    expect(paymentTypeLabel(PaymentType.UPI)).toBe('UPI');
    expect(paymentStatusLabel(PaymentStatus.Pending)).toBe('Pending');
    expect(proposalStatusLabel(ProposalStatus.MeetingArranged)).toBe('Meeting Arranged');
    expect(maritalStatusLabel(MaritalStatus.NeverMarried)).toBe('Never Married');
  });
});
