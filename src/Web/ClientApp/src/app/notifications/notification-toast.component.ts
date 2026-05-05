import { Component, OnInit, OnDestroy, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { AuthService } from 'src/api-authorization/auth.service';
import { SignalRService } from '../services/signalr.service';

interface Toast {
  id: number;
  itemTitle: string;
  projectId: number;
  itemId: number;
}

@Component({
  standalone: false,
  selector: 'app-notification-toast',
  template: `
    <div class="notification-container">
      @for (toast of toasts(); track toast.id) {
        <div class="notification-toast" role="alert">
          <span>You have been assigned to:</span>
          <a (click)="navigateTo(toast)"
             style="cursor:pointer; color:var(--pico-primary-inverse); font-weight:600; text-decoration:underline; text-underline-offset:2px; margin:0 4px;">
            {{ toast.itemTitle }}
          </a>
          <button class="notification-close" (click)="dismiss(toast.id)" aria-label="Dismiss">×</button>
        </div>
      }
    </div>
  `,
  styles: [`
    .notification-container {
      position: fixed;
      bottom: 1rem;
      right: 1rem;
      z-index: 9999;
      display: flex;
      flex-direction: column;
      gap: 0.5rem;
      max-width: 800px;
    }
    .notification-toast {
      background: var(--pico-primary-background);
      color: var(--pico-primary-inverse);
      padding: 0.75rem 1rem;
      border-radius: var(--pico-border-radius);
      box-shadow: var(--pico-box-shadow);
      display: flex;
      align-items: center;
      gap: 0.25rem;
      font-size: 0.875rem;
    }
    .notification-close {
      margin-left: auto;
      padding: 0 0.4rem;
      font-size: 1.1rem;
      line-height: 1;
      background: transparent;
      border: none;
      color: inherit;
      cursor: pointer;
    }
  `]
})
export class NotificationToastComponent implements OnInit, OnDestroy {
  toasts = signal<Toast[]>([]);
  private _counter = 0;
  private _sub: Subscription | null = null;

  constructor(private signalR: SignalRService, private router: Router, private authService: AuthService) {}

  ngOnInit(): void {
    this.authService.isAuthenticated$.subscribe(isAuthenticated => {
      if (isAuthenticated && !this._sub) {
        this._sub = this.signalR.userNotifications$.subscribe(event => {
          if (event.eventType === 'item-assigned') {
            const toast: Toast = {
              id: ++this._counter,
              itemTitle: event.payload.title,
              projectId: event.payload.projectId,
              itemId: event.payload.id
            };
            this.toasts.update(list => [...list, toast]);
            setTimeout(() => this.dismiss(toast.id), 30000);
          }
        });
      } else if (!isAuthenticated && this._sub) {
        this._sub.unsubscribe();
        this._sub = null;
        this.toasts.set([]);
      }
    });
  }

  ngOnDestroy(): void {
    this._sub?.unsubscribe();
  }

  dismiss(id: number): void {
    this.toasts.update(list => list.filter(t => t.id !== id));
  }

  navigateTo(toast: Toast): void {
    this.router.navigate(['/projects', toast.projectId], { queryParams: { item: toast.itemId } });
    this.dismiss(toast.id);
  }
}
