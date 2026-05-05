import { Injectable, NgZone } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { Subject } from 'rxjs';

export interface ProjectUpdateEvent {
  eventType: string;
  payload: any;
}

export interface UserNotificationEvent {
  eventType: string;
  payload: {
    id: number;
    projectId: number;
    title: string;
    itemUrl: string;
    assigneeName?: string;
  };
}

@Injectable({ providedIn: 'root' })
export class SignalRService {
  private _connection: signalR.HubConnection | null = null;

  constructor(private ngZone: NgZone) {}

  private _projectUpdates = new Subject<ProjectUpdateEvent>();
  projectUpdates$ = this._projectUpdates.asObservable();

  private _userNotifications = new Subject<UserNotificationEvent>();
  userNotifications$ = this._userNotifications.asObservable();

  async start(): Promise<void> {
    if (this._connection?.state === signalR.HubConnectionState.Connected) return;

    this._connection = new signalR.HubConnectionBuilder()
      .withUrl('/hubs/project', { withCredentials: true })
      .withAutomaticReconnect()
      .configureLogging(signalR.LogLevel.Warning)
      .build();

    this._connection.on('ProjectUpdated', (data: ProjectUpdateEvent) => {
       this.ngZone.run(() => this._projectUpdates.next(data));
    });

    this._connection.on('UserNotification', (data: UserNotificationEvent) => {
      this.ngZone.run(() => this._userNotifications.next(data));
    });

    try {
      await this._connection.start();
    } catch (err) {
      console.error('SignalR connection error:', err);
    }
  }

  async stop(): Promise<void> {
    if (this._connection) {
      await this._connection.stop();
      this._connection = null;
    }
  }

  async joinProject(projectId: number): Promise<void> {
    if (this._connection?.state === signalR.HubConnectionState.Connected) {
      await this._connection.invoke('JoinProject', projectId.toString());
    }
  }

  async leaveProject(projectId: number): Promise<void> {
    if (this._connection?.state === signalR.HubConnectionState.Connected) {
      await this._connection.invoke('LeaveProject', projectId.toString());
    }
  }
}
