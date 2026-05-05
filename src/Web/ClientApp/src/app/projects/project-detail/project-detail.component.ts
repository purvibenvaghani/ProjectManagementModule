import { Component, OnInit, OnDestroy, ViewChild, signal, ChangeDetectorRef } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription, skip } from 'rxjs';
import {
  ProjectsClient, ProjectToDoItemsClient, StatusesClient,
  ProjectDto, ProjectToDoItemDto, StatusDto, UserDto,
  CreateProjectToDoItemCommand, UpdateProjectToDoItemCommand,
  AssignProjectToDoItemCommand, ChangeProjectToDoItemStatusCommand
} from '../../web-api-client';
import { UsersClient } from '../../web-api-client';
import { SignalRService } from '../../services/signalr.service';
import { CreateEditItemComponent, ItemFormData } from '../create-edit-item/create-edit-item.component';

type ViewMode = 'list' | 'kanban';

@Component({
  standalone: false,
  selector: 'app-project-detail',
  templateUrl: './project-detail.component.html',
  styleUrls: ['./project-detail.component.scss']
})
export class ProjectDetailComponent implements OnInit, OnDestroy {
  @ViewChild('itemDialog') itemDialogRef!: CreateEditItemComponent;

  projectId!: number;
  project = signal<ProjectDto | null>(null);
  items = signal<ProjectToDoItemDto[]>([]);
  statuses = signal<StatusDto[]>([]);
  users = signal<UserDto[]>([]);
  loading = signal(true);
  view = signal<ViewMode>('kanban');
  editingItem = signal<ProjectToDoItemDto | null>(null);
  error = signal('');

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private projectsClient: ProjectsClient,
    private itemsClient: ProjectToDoItemsClient,
    private statusesClient: StatusesClient,
    private usersClient: UsersClient,
    private signalR: SignalRService,
    private cdr: ChangeDetectorRef
  ) {}

  private _rtSub: Subscription | null = null;
  private _qpSub: Subscription | null = null;
  private _paramsSub: Subscription | null = null;
  private _pendingOpenItemId: number | null = null;

  ngOnInit(): void {
    // Watch for route parameter changes (when navigating between projects)
    this._paramsSub = this.route.params.subscribe(params => {
      const newProjectId = Number(params['id']);
      if (newProjectId === this.projectId) return; // Same project, no need to reload
      
      this.projectId = newProjectId;
      this.loadAll().then(() => {
        // After loading new project data, check if there's a pending item to open
        const itemId = this.route.snapshot.queryParamMap.get('item');
        if (itemId) {
          this.openItemById(Number(itemId));
        }
      });
    });

    // Watch for query parameter changes (item to open)
    this._qpSub = this.route.queryParams.subscribe(params => {
      const rawId = params['item'];
      if (!rawId) return;
      const itemId = Number(rawId);
      // Only open if we're still on the same project and data is ready
      if (this.items().length > 0) {
        this.openItemById(itemId);
      } else {
        this._pendingOpenItemId = itemId;
      }
    });

    // Initial load
    this.projectId = Number(this.route.snapshot.paramMap.get('id'));
    this.loadAll().then(() => {
      if (this._pendingOpenItemId !== null) {
        this.openItemById(this._pendingOpenItemId);
        this._pendingOpenItemId = null;
      }
    });

    this.startRealTime();
  }

  private openItemById(itemId: number): void {
    const item = this.items().find(i => i.id === itemId);
    if (!item) return;
    this.editingItem.set(item);
    this.cdr.detectChanges();
    this.itemDialogRef?.open();
  }



  ngOnDestroy(): void {
    this._rtSub?.unsubscribe();
    this._qpSub?.unsubscribe();
    this._paramsSub?.unsubscribe();
    this.signalR.leaveProject(this.projectId);
  }


  private loadAll(): Promise<void> {
    this.loading.set(true);
    return Promise.all([
      this.projectsClient.getProjects().toPromise(),
      this.itemsClient.getProjectToDoItems(this.projectId).toPromise(),
      this.statusesClient.getStatuses().toPromise(),
      this.usersClient.getUserList().toPromise()
    ]).then(([projects, items, statuses, users]) => {
      const proj = projects?.find(p => p.id === this.projectId) ?? null;
      this.project.set(proj);
      this.items.set(items ?? []);
      this.statuses.set(statuses ?? []);
      this.users.set(users ?? []);
      this.loading.set(false);
      
      // Rejoin SignalR for the new project if project changed
      this.signalR.joinProject(this.projectId);
    }).catch(() => {
      this.error.set('Failed to load project data.');
      this.loading.set(false);
    });
  }

  private reloadItems(): void {
    this.itemsClient.getProjectToDoItems(this.projectId).subscribe({
      next: items => this.items.set(items)
    });
  }

  private startRealTime(): void {
    this.signalR.start().then(() => this.signalR.joinProject(this.projectId));

    this._rtSub = this.signalR.projectUpdates$.subscribe(event => {
      const p = event.payload;
      switch (event.eventType) {
        case 'item-created':
          // Re-fetch the new item and add it
          this.itemsClient.getProjectToDoItemById(p.id).subscribe({
            next: item => this.items.update(list => [...list, item])
          });
          break;
        case 'item-updated':
          this.itemsClient.getProjectToDoItemById(p.id).subscribe({
            next: updated => this.items.update(list =>
              list.map(i => i.id === updated.id ? updated : i))
          });
          break;
        case 'item-status-changed':
          this.items.update(list => list.map(i =>
            i.id === p.id
              ? { ...i, statusId: p.statusId, statusName: p.newStatusName } as ProjectToDoItemDto
              : i));
          break;
        case 'item-assigned':
          this.items.update(list => list.map(i =>
            i.id === p.id
              ? { ...i, assigneeId: p.assigneeId, assigneeName: p.assigneeName } as ProjectToDoItemDto
              : i));
          break;
        case 'item-deleted':
          this.items.update(list => list.filter(i => i.id !== p.id));
          break;
      }
    });
  }

  // View toggle
  setView(v: ViewMode): void { this.view.set(v); }

  // Create/Edit item
  openCreateDialog(): void {
    this.editingItem.set(null);
    this.itemDialogRef.open();
  }

  openEditDialog(item: ProjectToDoItemDto): void {
    this.editingItem.set(item);
    this.itemDialogRef.open();
  }

  onItemSaved(form: ItemFormData): void {
    if (form.id) {
      // Edit
      const cmd = new UpdateProjectToDoItemCommand({
        id: form.id,
        title: form.title,
        description: form.description,
        dueDate: form.dueDate ? new Date(form.dueDate) : undefined
      });
      this.itemsClient.updateProjectToDoItem(form.id, cmd).subscribe({
        next: () => {
          this.itemDialogRef.close();
          // Also handle assignee and status changes
          this.handleAssigneeChange(form);
          this.handleStatusChange(form);
        },
        error: err => { this.itemDialogRef.error = err?.detail ?? 'Failed to save.'; }
      });
    } else {
      // Create
      const cmd = new CreateProjectToDoItemCommand({
        projectId: this.projectId,
        title: form.title,
        description: form.description,
        dueDate: form.dueDate ? new Date(form.dueDate) : undefined,
        statusId: form.statusId,
        assigneeId: form.assigneeId
      });
      this.itemsClient.createProjectToDoItem(cmd).subscribe({
        next: () => { this.itemDialogRef.close(); },
        error: err => { this.itemDialogRef.error = err?.detail ?? 'Failed to create.'; }
      });
    }
  }

  private handleAssigneeChange(form: ItemFormData): void {
    const current = this.items().find(i => i.id === form.id);
    if (current && current.assigneeId !== form.assigneeId) {
      const cmd = new AssignProjectToDoItemCommand({
        id: form.id!,
        assigneeId: form.assigneeId
      });
      this.itemsClient.assignProjectToDoItem(form.id!, cmd).subscribe();
    }
  }

  private handleStatusChange(form: ItemFormData): void {
    const current = this.items().find(i => i.id === form.id);
    if (current && current.statusId !== form.statusId) {
      const cmd = new ChangeProjectToDoItemStatusCommand({
        id: form.id!,
        statusId: form.statusId
      });
      this.itemsClient.changeProjectToDoItemStatus(form.id!, cmd).subscribe();
    }
  }

  // Delete item
  deleteItem(item: ProjectToDoItemDto): void {
    if (!confirm(`Delete "${item.title}"?`)) return;
    this.itemsClient.deleteProjectToDoItem(item.id!).subscribe({
      next: () => this.items.update(list => list.filter(i => i.id !== item.id))
    });
  }

  // Status change from kanban drag-drop
  onStatusChange(event: { item: ProjectToDoItemDto; statusId: number }): void {
    const cmd = new ChangeProjectToDoItemStatusCommand({
      id: event.item.id!,
      statusId: event.statusId
    });
    this.itemsClient.changeProjectToDoItemStatus(event.item.id!, cmd).subscribe({
      next: () => {
        const status = this.statuses().find(s => s.id === event.statusId);
        this.items.update(list => list.map(i =>
          i.id === event.item.id
            ? { ...i, statusId: event.statusId, statusName: status?.name ?? '' } as ProjectToDoItemDto
            : i));
      }
    });
  }

  formatDate(date?: Date): string {
    if (!date) return '—';
    return new Date(date).toLocaleDateString();
  }

  goBack(): void {
    this.router.navigate(['/projects']);
  }
}
