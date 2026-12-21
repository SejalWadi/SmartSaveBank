export interface LoginResponse {
  token: string;
  userId: number;
  name: string;
  email: string;
  role: 'Customer' | 'Admin';
}
export interface Account {
  id: number; userId: number; accountNumber: string; holderName: string; balance: number; createdAt: string;
}
export interface Txn {
  id: number; userId: number; accountNumber: string; type: string; amount: number; balanceAfter: number; note: string; createdAt: string;
}
export interface Goal {
  id: number; name: string; icon: string; targetAmount: number; savedAmount: number; autoSaveAmount: number; isCompleted: boolean; createdAt: string;
}
export interface Loan {
  id: number; userId: number; customerName: string; amount: number; months: number; purpose: string; emi: number; status: 'Pending' | 'Approved' | 'Rejected'; createdAt: string;
}
export interface AppNotification {
  id: number; message: string; isRead: boolean; createdAt: string;
}
export const utc = (s: string) => (s.endsWith('Z') ? s : s + 'Z');
export function calcEmi(amount: number, months: number): number {
  if (!amount || !months) return 0;
  return Math.round(((amount + amount * 0.10 * months / 12) / months) * 100) / 100;
}
export function errorText(err: any): string {
  const body = err?.error;
  if (typeof body === 'string' && body) return body;
  return body?.title ?? (err?.status === 0 ? 'Server is not running.' : `Error ${err?.status}`);
}
