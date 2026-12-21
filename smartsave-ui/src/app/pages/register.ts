import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../auth.service';
import { errorText } from '../models';

@Component({
  selector: 'app-register', imports: [ReactiveFormsModule, RouterLink],
  template: `<div class="auth-wrap single"><form class="card auth" [formGroup]="form" (ngSubmit)="register()"><h2>Open your account</h2><p class="muted">It takes 30 seconds. No paperwork.</p><label>Full name<input formControlName="name"/>@if(form.controls.name.touched&&form.controls.name.invalid){<small class="error">Name needs at least 3 letters.</small>}</label><label>Email<input formControlName="email" type="email"/>@if(form.controls.email.touched&&form.controls.email.invalid){<small class="error">Enter a valid email.</small>}</label><label>Password<input formControlName="password" type="password"/>@if(form.controls.password.touched&&form.controls.password.invalid){<small class="error">At least 6 characters.</small>}</label><button class="btn full" [disabled]="form.invalid||busy()">Create account</button><p class="error">{{error()}}</p><p>Already a customer? <a routerLink="/login">Login</a></p></form></div>`
})
export class RegisterPage {
  private auth = inject(AuthService); private router = inject(Router);
  form = inject(FormBuilder).nonNullable.group({ name: ['', [Validators.required, Validators.minLength(3)]], email: ['', [Validators.required, Validators.email]], password: ['', [Validators.required, Validators.minLength(6)]] });
  busy = signal(false); error = signal('');
  register() { this.busy.set(true); this.auth.register(this.form.getRawValue()).subscribe({ next: res => { this.auth.saveLogin(res); this.router.navigateByUrl('/dashboard'); }, error: err => { this.error.set(errorText(err)); this.busy.set(false); } }); }
}
