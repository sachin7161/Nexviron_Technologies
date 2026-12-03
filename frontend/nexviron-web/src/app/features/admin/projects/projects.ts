
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { ProjectApiService } from '../../../core/services/project-api.service';
import {
  ProjectItem,
  ProjectCreateRequest,
  ProjectUpdateRequest
} from '../../../core/models/project.model';

@Component({
  selector: 'app-admin-projects',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './projects.html',
  styleUrl: './projects.scss'
})
export class Projects implements OnInit {
  projects: ProjectItem[] = [];

  searchText = '';
  statusFilter: 'all' | 'active' | 'inactive' = 'all';

  isLoading = false;
  isFormOpen = false;
  isEditing = false;
  showDeleteConfirmation = false;

  errorMessage = '';
  successMessage = '';

  selectedProject: ProjectItem | null = null;
  selectedImage: File | null = null;
  imagePreview: string | null = null;

  form = this.emptyForm();

  constructor(private readonly projectApi: ProjectApiService) {}

  ngOnInit(): void {
    this.loadProjects();
  }

  private emptyForm() {
    return {
      title: '',
      shortDescription: '',
      description: '',
      clientName: '',
      projectUrl: '',
      displayOrder: 0,
      isFeatured: false,
      isActive: true
    };
  }

  get filteredProjects(): ProjectItem[] {
    const query = this.searchText.trim().toLowerCase();

    return this.projects.filter(project => {
      const matchesSearch =
        project.title.toLowerCase().includes(query) ||
        (project.shortDescription ?? '').toLowerCase().includes(query) ||
        (project.clientName ?? '').toLowerCase().includes(query);

      const matchesStatus =
        this.statusFilter === 'all' ||
        (this.statusFilter === 'active' && project.isActive) ||
        (this.statusFilter === 'inactive' && !project.isActive);

      return matchesSearch && matchesStatus;
    });
  }

  get activeCount(): number {
    return this.projects.filter(project => project.isActive).length;
  }

  get inactiveCount(): number {
    return this.projects.filter(project => !project.isActive).length;
  }

  get featuredCount(): number {
    return this.projects.filter(project => project.isFeatured).length;
  }

  loadProjects(): void {
    this.isLoading = true;
    this.errorMessage = '';

    this.projectApi.getAll().subscribe({
      next: projects => {
        this.projects = Array.isArray(projects) ? projects : [];
        this.isLoading = false;
      },
      error: error => {
        console.error('Projects API error:', error);
        this.errorMessage =
          error?.error?.message ?? 'Unable to load projects.';
        this.isLoading = false;
      }
    });
  }

  openCreateForm(): void {
    this.isEditing = false;
    this.selectedProject = null;
    this.selectedImage = null;
    this.imagePreview = null;
    this.form = this.emptyForm();
    this.errorMessage = '';
    this.successMessage = '';
    this.isFormOpen = true;
  }

  openEditForm(project: ProjectItem): void {
    this.isEditing = true;
    this.selectedProject = project;
    this.selectedImage = null;
    this.imagePreview = project.imageUrl
      ? this.getImageUrl(project.imageUrl)
      : null;

    this.form = {
      title: project.title,
      shortDescription: project.shortDescription ?? '',
      description: project.description ?? '',
      clientName: project.clientName ?? '',
      projectUrl: project.projectUrl ?? '',
      displayOrder: project.displayOrder,
      isFeatured: project.isFeatured,
      isActive: project.isActive
    };

    this.errorMessage = '';
    this.successMessage = '';
    this.isFormOpen = true;
  }

  onImageSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) {
      return;
    }

    const allowedTypes = ['image/jpeg', 'image/png', 'image/webp'];

    if (!allowedTypes.includes(file.type)) {
      this.errorMessage = 'Only JPG, PNG and WEBP images are allowed.';
      input.value = '';
      return;
    }

    if (file.size > 5 * 1024 * 1024) {
      this.errorMessage = 'Image size cannot exceed 5 MB.';
      input.value = '';
      return;
    }

    this.errorMessage = '';
    this.selectedImage = file;

    const reader = new FileReader();
    reader.onload = () => {
      this.imagePreview = reader.result as string;
    };
    reader.readAsDataURL(file);
  }

  closeForm(): void {
    if (this.isLoading) {
      return;
    }

    this.isFormOpen = false;
    this.errorMessage = '';
  }

  saveProject(): void {
    this.errorMessage = '';
    this.successMessage = '';

    const title = this.form.title.trim();

    if (!title) {
      this.errorMessage = 'Project title is required.';
      return;
    }

    const request: ProjectCreateRequest = {
      title,
      shortDescription: this.form.shortDescription.trim(),
      description: this.form.description.trim(),
      clientName: this.form.clientName.trim(),
      projectUrl: this.form.projectUrl.trim(),
      displayOrder: Number(this.form.displayOrder) || 0,
      isFeatured: this.form.isFeatured,
      imageFile: this.selectedImage
    };

    this.isLoading = true;

    if (this.isEditing && this.selectedProject) {
      const updateRequest: ProjectUpdateRequest = {
        ...request,
        projectId: this.selectedProject.projectId,
        isActive: this.form.isActive
      };

      this.projectApi.update(updateRequest).subscribe({
        next: () => {
          this.isLoading = false;
          this.isFormOpen = false;
          this.successMessage = 'Project updated successfully.';
          this.loadProjects();
        },
        error: error => {
          this.isLoading = false;
          this.errorMessage =
            error?.error?.message ?? 'Unable to update project.';
        }
      });

      return;
    }

    this.projectApi.create(request).subscribe({
      next: () => {
        this.isLoading = false;
        this.isFormOpen = false;
        this.successMessage = 'Project created successfully.';
        this.loadProjects();
      },
      error: error => {
        this.isLoading = false;
        this.errorMessage =
          error?.error?.message ?? 'Unable to create project.';
      }
    });
  }

  toggleStatus(project: ProjectItem): void {
    const request: ProjectUpdateRequest = {
      projectId: project.projectId,
      title: project.title,
      shortDescription: project.shortDescription ?? '',
      description: project.description ?? '',
      clientName: project.clientName ?? '',
      projectUrl: project.projectUrl ?? '',
      displayOrder: project.displayOrder,
      isFeatured: project.isFeatured,
      isActive: !project.isActive,
      imageFile: null
    };

    this.isLoading = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.projectApi.update(request).subscribe({
      next: () => {
        this.isLoading = false;
        this.successMessage = project.isActive
          ? 'Project deactivated successfully.'
          : 'Project activated successfully.';
        this.loadProjects();
      },
      error: error => {
        this.isLoading = false;
        this.errorMessage =
          error?.error?.message ?? 'Unable to update project status.';
      }
    });
  }

  requestDelete(project: ProjectItem): void {
    this.selectedProject = project;
    this.showDeleteConfirmation = true;
    this.errorMessage = '';
  }

  cancelDelete(): void {
    if (this.isLoading) {
      return;
    }

    this.showDeleteConfirmation = false;
    this.selectedProject = null;
  }

  confirmDelete(): void {
    if (!this.selectedProject || this.isLoading) {
      return;
    }

    this.isLoading = true;
    this.errorMessage = '';

    this.projectApi.delete(this.selectedProject.projectId).subscribe({
      next: () => {
        this.isLoading = false;
        this.showDeleteConfirmation = false;
        this.successMessage = 'Project deleted successfully.';
        this.selectedProject = null;
        this.loadProjects();
      },
      error: error => {
        this.isLoading = false;
        this.errorMessage =
          error?.error?.message ?? 'Unable to delete project.';
      }
    });
  }

  getImageUrl(imageUrl: string): string {
    if (/^https?:\/\//i.test(imageUrl)) {
      return imageUrl;
    }

    return `${environmentApiBaseUrl()}${imageUrl}`;
  }

  trackById(_: number, project: ProjectItem): number {
    return project.projectId;
  }
}

// Replace this with your existing environment.apiUrl property.
function environmentApiBaseUrl(): string {
  return 'https://localhost:7082';
}
