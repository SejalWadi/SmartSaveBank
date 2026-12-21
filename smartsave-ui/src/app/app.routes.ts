import { Routes } from '@angular/router';
import { roleGuard } from './auth.guard';
import { LoginPage } from './pages/login';

export const routes: Routes = [
  { path: 'login', component: LoginPage, title: 'Login · SmartSave' },
  { path: 'register', loadComponent: () => import('./pages/register').then(m => m.RegisterPage), title: 'Register · SmartSave' },
  { path: 'dashboard', canActivate: [roleGuard('Customer')], loadComponent: () => import('./pages/dashboard').then(m => m.DashboardPage), title: 'Dashboard · SmartSave' },
  { path: 'transfer', canActivate: [roleGuard('Customer')], loadComponent: () => import('./pages/transfer').then(m => m.TransferPage), title: 'Transfer · SmartSave' },
  { path: 'history', canActivate: [roleGuard('Customer')], loadComponent: () => import('./pages/history').then(m => m.HistoryPage), title: 'History · SmartSave' },
  { path: 'goals', canActivate: [roleGuard('Customer')], loadComponent: () => import('./pages/goals').then(m => m.GoalsPage), title: 'Goals · SmartSave' },
  { path: 'loans', canActivate: [roleGuard('Customer')], loadComponent: () => import('./pages/loans').then(m => m.LoansPage), title: 'Loans · SmartSave' },
  { path: 'notifications', canActivate: [roleGuard('Customer')], loadComponent: () => import('./pages/notifications').then(m => m.NotificationsPage), title: 'Alerts · SmartSave' },
  { path: 'admin', canActivate: [roleGuard('Admin')], loadComponent: () => import('./pages/admin-dashboard').then(m => m.AdminDashboardPage), title: 'Admin · SmartSave' },
  { path: 'admin/loans', canActivate: [roleGuard('Admin')], loadComponent: () => import('./pages/admin-loans').then(m => m.AdminLoansPage), title: 'Loan approvals · SmartSave' },
  { path: '', pathMatch: 'full', redirectTo: 'login' },
  { path: '**', redirectTo: 'login' }
];
