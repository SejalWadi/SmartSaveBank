import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Account, AppNotification, Goal, Loan, Txn } from './models';

@Injectable({ providedIn: 'root' })
export class BankService {
  private http = inject(HttpClient);
  myAccount() { return this.http.get<Account>('/api/accounts/my'); }
  openAccount() { return this.http.post<Account>('/api/accounts/open', {}); }
  allAccounts() { return this.http.get<Account[]>('/api/accounts'); }
  myTransactions() { return this.http.get<Txn[]>('/api/transactions/my'); }
  allTransactions() { return this.http.get<Txn[]>('/api/transactions'); }
  deposit(amount: number, note: string) { return this.http.post<Txn>('/api/transactions/deposit', { amount, note }); }
  withdraw(amount: number, note: string) { return this.http.post<Txn>('/api/transactions/withdraw', { amount, note }); }
  transfer(toAccountNumber: string, amount: number, note: string) {
    return this.http.post<Txn>('/api/transactions/transfer', { toAccountNumber, amount, note });
  }
  myGoals() { return this.http.get<Goal[]>('/api/goals/my'); }
  createGoal(g: { name: string; icon: string; targetAmount: number; autoSaveAmount: number }) {
    return this.http.post<Goal>('/api/goals', g);
  }
  addToGoal(id: number, amount: number) { return this.http.post<Goal>(`/api/goals/${id}/add`, { amount }); }
  autoSave() { return this.http.post<string[]>('/api/goals/auto-save', {}); }
  closeGoal(id: number) { return this.http.delete(`/api/goals/${id}`); }
  myLoans() { return this.http.get<Loan[]>('/api/loans/my'); }
  applyLoan(l: { amount: number; months: number; purpose: string }) { return this.http.post<Loan>('/api/loans', l); }
  allLoans(status = '') { return this.http.get<Loan[]>('/api/loans', { params: status ? { status } : {} }); }
  approveLoan(id: number) { return this.http.post<Loan>(`/api/loans/${id}/approve`, {}); }
  rejectLoan(id: number) { return this.http.post<Loan>(`/api/loans/${id}/reject`, {}); }
  unread = signal(0);
  myNotifications() { return this.http.get<AppNotification[]>('/api/notifications/my'); }
  readAll() { return this.http.put('/api/notifications/read-all', {}); }
  refreshUnread() {
    this.myNotifications().subscribe(list => this.unread.set(list.filter(n => !n.isRead).length));
  }
}
