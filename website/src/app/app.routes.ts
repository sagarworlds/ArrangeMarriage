import { Routes } from '@angular/router';
import { HomeComponent } from './pages/home/home.component';
import { MemberDashboardComponent } from './pages/member-dashboard/member-dashboard.component';
import { AdminDashboardComponent } from './pages/admin-dashboard/admin-dashboard.component';
import { AboutComponent } from './pages/about/about.component';
import { ServicesComponent } from './pages/services/services.component';
import { MembershipComponent } from './pages/membership/membership.component';
import { SuccessStoriesComponent } from './pages/success-stories/success-stories.component';
import { ContactComponent } from './pages/contact/contact.component';
import { RegisterComponent } from './pages/register/register.component';
import { ProfileEditComponent } from './pages/profile-edit/profile-edit.component';
import { MatchesComponent } from './pages/matches/matches.component';
import { PaymentsComponent } from './pages/payments/payments.component';
import { MessagesComponent } from './pages/messages/messages.component';
import { AdminCandidatesComponent } from './pages/admin-candidates/admin-candidates.component';
import { AdminPaymentsComponent } from './pages/admin-payments/admin-payments.component';
import { AdminReportsComponent } from './pages/admin-reports/admin-reports.component';
import { LoginComponent } from './pages/login/login.component';
import { authGuard, staffGuard } from './guards/auth.guard';

export const routes: Routes = [
  { path: '', component: HomeComponent },
  { path: 'login', component: LoginComponent },
  { path: 'about', component: AboutComponent },
  { path: 'services', component: ServicesComponent },
  { path: 'membership', component: MembershipComponent },
  { path: 'success-stories', component: SuccessStoriesComponent },
  { path: 'contact', component: ContactComponent },
  { path: 'register', component: RegisterComponent },
  { path: 'dashboard', component: MemberDashboardComponent, canActivate: [authGuard] },
  { path: 'profile/edit', component: ProfileEditComponent, canActivate: [authGuard] },
  { path: 'matches', component: MatchesComponent, canActivate: [authGuard] },
  { path: 'payments', component: PaymentsComponent, canActivate: [authGuard] },
  { path: 'messages', component: MessagesComponent, canActivate: [authGuard] },
  { path: 'admin', component: AdminDashboardComponent, canActivate: [staffGuard] },
  { path: 'admin/candidates', component: AdminCandidatesComponent, canActivate: [staffGuard] },
  { path: 'admin/payments', component: AdminPaymentsComponent, canActivate: [staffGuard] },
  { path: 'admin/reports', component: AdminReportsComponent, canActivate: [staffGuard] },
  { path: '**', redirectTo: '' },
];
