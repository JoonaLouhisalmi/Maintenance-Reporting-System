import {
  Routes
} from '@angular/router';

import {
  ReportIssue
} from './pages/report-issue/report-issue';

import {
  Maintenance
} from './pages/maintenance/maintenance';

import {
  History
} from './pages/history/history';

import {
  IssueDetails
} from './pages/issue-details/issue-details';

import {
  Login
} from './pages/login/login';

import {
  Admin
} from './pages/admin/admin';

import {
  Account
} from './pages/account/account';

import {
  authGuard
} from './auth/auth.guard';

import {
  adminGuard
} from './auth/admin.guard';

export const routes:
  Routes = [

  {
    path: '',
    component: ReportIssue
  },

  {
    path: 'login',
    component: Login
  },

  {
    path: 'maintenance',
    component: Maintenance,
    canActivate: [
      authGuard
    ]
  },

  {
    path: 'maintenance/:id',
    component: IssueDetails,
    canActivate: [
      authGuard
    ]
  },

  {
    path: 'history',
    component: History,
    canActivate: [
      authGuard
    ]
  },

  {
    path: 'account',
    component: Account,
    canActivate: [
      authGuard
    ]
  },

  {
    path: 'admin',
    component: Admin,
    canActivate: [
      authGuard,
      adminGuard
    ]
  }
];