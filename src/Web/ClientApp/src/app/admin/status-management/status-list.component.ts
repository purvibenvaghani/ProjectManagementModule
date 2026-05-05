import { Component, OnInit, ViewChild, ElementRef, signal } from '@angular/core';
import { StatusesClient, StatusDto, CreateStatusCommand, UpdateStatusCommand } from '../../web-api-client';

@Component({
  standalone: false,
  selector: 'app-status-list',
  templateUrl: './status-list.component.html',
  styleUrls: ['./status-list.component.scss']
})
export class StatusListComponent implements OnInit {
  @ViewChild('createDialog') createDialogRef!: ElementRef<HTMLDialogElement>;
  @ViewChild('editDialog') editDialogRef!: ElementRef<HTMLDialogElement>;

  statuses = signal<StatusDto[]>([]);
  loading = signal(true);
  error = signal('');

  // For create/edit dialogs
  newStatus = { name: '', description: '', order: 0 };
  editingStatus: StatusDto | null = null;
  saveError = signal('');
  saving = signal(false);
  deleting = signal<number | null>(null);

  constructor(private client: StatusesClient) {}

  ngOnInit(): void {
    this.loadStatuses();
  }

  loadStatuses(): void {
    this.loading.set(true);
    this.error.set('');
    this.client.getStatuses().subscribe({
      next: statuses => {
        this.statuses.set(statuses);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Failed to load statuses.');
        this.loading.set(false);
      }
    });
  }

  showCreateDialog(): void {
    this.newStatus = { name: '', description: '', order: this.statuses().length };
    this.saveError.set('');
    this.createDialogRef.nativeElement.showModal();
  }

  cancelCreate(): void {
    this.createDialogRef.nativeElement.close();
  }

  createStatus(): void {
    if (!this.newStatus.name.trim()) return;
    this.saving.set(true);
    this.saveError.set('');

    const cmd = new CreateStatusCommand({
      name: this.newStatus.name.trim(),
      description: this.newStatus.description.trim() || undefined,
      order: this.newStatus.order
    });

    this.client.createStatus(cmd).subscribe({
      next: () => {
        this.saving.set(false);
        this.createDialogRef.nativeElement.close();
        this.loadStatuses();
      },
      error: err => {
        this.saving.set(false);
        this.saveError.set(this.extractError(err, 'Failed to update status.'));
      }
    });
  }

  showEditDialog(status: StatusDto): void {
    this.editingStatus = status;
    this.newStatus = { 
      name: status.name || '', 
      description: status.description || '',
      order: status.order ?? 0
    };
    this.saveError.set('');
    this.editDialogRef.nativeElement.showModal();
  }

  cancelEdit(): void {
    this.editDialogRef.nativeElement.close();
    this.editingStatus = null;
  }

  updateStatus(): void {
    if (!this.newStatus.name.trim() || !this.editingStatus) return;
    this.saving.set(true);
    this.saveError.set('');

    const cmd = new UpdateStatusCommand({
      id: this.editingStatus.id,
      name: this.newStatus.name.trim(),
      description: this.newStatus.description.trim() || undefined,
      order: this.newStatus.order
    });

    this.client.statusesPUT(this.editingStatus.id!, cmd).subscribe({
      next: () => {
        this.saving.set(false);
        this.editDialogRef.nativeElement.close();
        this.editingStatus = null;
        this.loadStatuses();
      },
      error: err => {
        this.saving.set(false);
        this.saveError.set(this.extractError(err, 'Failed to update status.'));
      }
    });
  }

  deleteStatus(id: number): void {
    if (confirm('Are you sure you want to delete this status?')) {
      this.deleting.set(id);
      this.client.statusesDELETE(id).subscribe({
        next: () => {
          this.deleting.set(null);
          this.loadStatuses();
        },
        error: err => {
          this.deleting.set(null);
          this.saveError.set(this.extractError(err, 'Failed to update status.'));
        }
      });
    }
  }

  private extractError(err: any, fallback: string): string {
    let body: any = null;
    if (typeof err?.response === 'string' && err.response) {
      try { body = JSON.parse(err.response); } catch { /* not JSON */ }
    }

    if (!body && err?.error && typeof err.error === 'object') {
      body = err.error;
    }
    if (!body) body = err;

    const errors = body?.errors as Record<string, string[]> | undefined;
    if (errors) {
      const first = Object.values(errors).flat()[0];
      if (first) return first;
    }


    return body?.detail ?? body?.title ?? fallback;
  }

}
