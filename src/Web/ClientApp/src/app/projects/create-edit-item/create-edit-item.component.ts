import { ChangeDetectionStrategy, Component, Input, Output, EventEmitter, ViewChild, ElementRef, ChangeDetectorRef, OnChanges } from '@angular/core';
import { ProjectToDoItemDto, StatusDto, UserDto } from '../../web-api-client';

export interface ItemFormData {
  id?: number;
  projectId: number;
  title: string;
  description?: string;
  dueDate?: string;
  statusId: number;
  assigneeId?: string;
}

@Component({
  standalone: false,
  selector: 'app-create-edit-item',
  templateUrl: './create-edit-item.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CreateEditItemComponent implements OnChanges {
  @ViewChild('dialog') dialogRef!: ElementRef<HTMLDialogElement>;

  @Input() projectId!: number;
  @Input() statuses: StatusDto[] = [];
  @Input() users: UserDto[] = [];
  @Input() editItem: ProjectToDoItemDto | null = null;

  @Output() saved = new EventEmitter<ItemFormData>();
  @Output() cancelled = new EventEmitter<void>();

  form: ItemFormData = { projectId: 0, title: '', statusId: 0 };
  saving = false;
  error = '';

  get isEdit(): boolean {
    return this.editItem != null;
  }

  constructor(private cdr: ChangeDetectorRef) {}

  ngOnChanges(): void {
    this.form = {
      projectId: this.projectId,
      title: this.editItem?.title ?? '',
      description: this.editItem?.description ?? undefined,
      dueDate: this.editItem?.dueDate
        ? new Date(this.editItem.dueDate).toISOString().substring(0, 10)
        : undefined,
      statusId: this.editItem?.statusId ?? (this.statuses[0]?.id ?? 0),
      assigneeId: this.editItem?.assigneeId ?? undefined
    };
  }

  open(): void {
    this.error = '';
    this.saving = false;
    this.cdr.detectChanges();
    this.dialogRef.nativeElement.showModal();
  }

  close(): void {
    this.dialogRef.nativeElement.close();
  }

  cancel(): void {
    this.close();
    this.cancelled.emit();
  }

  submit(): void {
    if (!this.form.title.trim()) return;
    this.form.id = this.editItem?.id;
    this.saved.emit({ ...this.form });
  }
}
