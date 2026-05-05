import { Component, OnInit, ViewChild, ElementRef, signal } from '@angular/core';
import { Router } from '@angular/router';
import { ProjectsClient, ProjectDto, CreateProjectCommand } from '../../web-api-client';

@Component({
  standalone: false,
  selector: 'app-project-list',
  templateUrl: './project-list.component.html',
  styleUrls: ['./project-list.component.scss']
})
export class ProjectListComponent implements OnInit {
  @ViewChild('createDialog') createDialogRef!: ElementRef<HTMLDialogElement>;

  projects = signal<ProjectDto[]>([]);
  loading = signal(true);
  error = signal('');

  newProject = { title: '', description: '', projectKey: '' };
  saveError = signal('');
  saving = signal(false);

  constructor(private client: ProjectsClient, private router: Router) {}

  ngOnInit(): void {
    this.loadProjects();
  }

  loadProjects(): void {
    this.loading.set(true);
    this.client.getProjects().subscribe({
      next: projects => { this.projects.set(projects); this.loading.set(false); },
      error: () => { this.error.set('Failed to load projects.'); this.loading.set(false); }
    });
  }

  openProject(id: number): void {
    this.router.navigate(['/projects', id]);
  }

  showCreateDialog(): void {
    this.newProject = { title: '', description: '', projectKey: '' };
    this.saveError.set('');
    this.createDialogRef.nativeElement.showModal();
  }

  cancelCreate(): void {
    this.createDialogRef.nativeElement.close();
  }

  createProject(): void {
    if (!this.newProject.title || !this.newProject.projectKey) return;
    this.saving.set(true);
    this.saveError.set('');

    const cmd = new CreateProjectCommand({
      title: this.newProject.title,
      description: this.newProject.description || undefined,
      projectKey: this.newProject.projectKey
    });

    this.client.createProject(cmd).subscribe({
      next: () => {
        this.saving.set(false);
        this.createDialogRef.nativeElement.close();
        this.loadProjects();
      },
      error: err => {
        this.saving.set(false);
        this.saveError.set(err?.detail ?? 'Failed to create project.');
      }
    });
  }
}
