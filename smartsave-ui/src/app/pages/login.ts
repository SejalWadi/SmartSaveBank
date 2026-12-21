import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../auth.service';
import { errorText } from '../models';

@Component({
  selector: 'app-login', imports: [FormsModule, RouterLink],
  template: `<div class="auth-wrap"><section class="auth-side"><h1>Save smarter.<br />Bank simpler.</h1><p>Transfers, savings goals with auto-save, and loans in one place.</p><ul><li>🎯 Savings goals that fill themselves</li><li>⚡ Instant transfers between accounts</li><li>🔒 Secured with JWT</li></ul></section><form class="card auth" #f="ngForm" (ngSubmit)="login()"><h2>Welcome back</h2><p class="muted">Log in to SmartSave Bank</p><label>Email <input name="email" type="email" [(ngModel)]="email" required email /></label><label>Password <input name="password" type="password" [(ngModel)]="password" required /></label><button class="btn full" [disabled]="f.invalid || busy()">{{ busy() ? 'Please wait…' : 'Login' }}</button><p class="error">{{ error() }}</p><p>New here? <a routerLink="/register">Open a free account</a></p><p class="hint">Admin demo: admin&#64;smartsave.com / Admin&#64;123</p></form></div>`
})
export class LoginPage {
  private auth = inject(AuthService); private router = inject(Router);
  email = ''; password = ''; busy = signal(false); error = signal('');
  constructor() { if (this.auth.isLoggedIn()) this.router.navigateByUrl(this.auth.homeUrl()); }
  login() { this.busy.set(true); this.error.set(''); this.auth.login(this.email, this.password).subscribe({ next: res => { this.auth.saveLogin(res); this.router.navigateByUrl(this.auth.homeUrl()); }, error: err => { this.error.set(errorText(err)); this.busy.set(false); } }); }
}
