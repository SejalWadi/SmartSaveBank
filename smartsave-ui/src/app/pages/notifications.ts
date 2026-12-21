import { Component, inject, OnInit, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { BankService } from '../bank.service';
import { AppNotification, utc } from '../models';
@Component({selector:'app-notifications',imports:[DatePipe],template:`<h1>Alerts</h1><div class="card">@for(n of list();track n.id){<div class="alert" [class.unread]="!n.isRead"><span>{{n.message}}</span><span class="muted small">{{utc(n.createdAt)|date:'d MMM, h:mm a'}}</span></div>}@empty{<p class="muted">No alerts yet.</p>}</div>`})
export class NotificationsPage implements OnInit{private bank=inject(BankService);utc=utc;list=signal<AppNotification[]>([]);ngOnInit(){this.bank.myNotifications().subscribe(list=>{this.list.set(list);this.bank.readAll().subscribe(()=>this.bank.unread.set(0))})}}
