import { ChangeDetectionStrategy, Component, Input, Output, EventEmitter } from '@angular/core';
import { ProjectToDoItemDto, StatusDto } from '../../web-api-client';

@Component({
  standalone: false,
  selector: 'app-kanban-board',
  templateUrl: './kanban-board.component.html',
  styleUrls: ['./kanban-board.component.scss'],
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class KanbanBoardComponent {
  @Input() items: ProjectToDoItemDto[] = [];
  @Input() statuses: StatusDto[] = [];

  @Output() statusChange = new EventEmitter<{ item: ProjectToDoItemDto; statusId: number }>();
  @Output() editItem = new EventEmitter<ProjectToDoItemDto>();
  @Output() deleteItem = new EventEmitter<ProjectToDoItemDto>();

  draggedItem: ProjectToDoItemDto | null = null;

  itemsForStatus(statusId: number): ProjectToDoItemDto[] {
    return this.items.filter(i => i.statusId === statusId);
  }

  onDragStart(event: DragEvent, item: ProjectToDoItemDto): void {
    this.draggedItem = item;
    event.dataTransfer?.setData('text/plain', item.id!.toString());
  }

  onDragOver(event: DragEvent): void {
    event.preventDefault();
    (event.currentTarget as HTMLElement).classList.add('drag-over');
  }

  onDragLeave(event: DragEvent): void {
    (event.currentTarget as HTMLElement).classList.remove('drag-over');
  }

  onDrop(event: DragEvent, status: StatusDto): void {
    event.preventDefault();
    (event.currentTarget as HTMLElement).classList.remove('drag-over');
    if (this.draggedItem && this.draggedItem.statusId !== status.id) {
      this.statusChange.emit({ item: this.draggedItem, statusId: status.id! });
    }
    this.draggedItem = null;
  }

  formatDate(date?: Date): string {
    if (!date) return '';
    return new Date(date).toLocaleDateString();
  }
}
