
import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { environment } from '../../../core/environments/environment';
import {
  TechnologyItem,
  TechnologyCreateRequest,
  TechnologyUpdateRequest
} from '../../../core/models/technology.model';
import { TechnologyApiService } from '../../../core/services/technology-api.service';

@Component({
  selector: 'app-technologies',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './technologies.html',
  styleUrl: './technologies.scss'
})
export class Technologies implements OnInit {
  private readonly api = inject(TechnologyApiService);

  technologies: TechnologyItem[] = [];
  filteredTechnologies: TechnologyItem[] = [];

  loading = false;
  saving = false;
  deleting = false;

  errorMessage = '';
  successMessage = '';

  searchText = '';
  statusFilter: 'all' | 'active' | 'inactive' = 'all';

  showForm = false;
  showDeleteDialog = false;
  isEditMode = false;

  selectedTechnology: TechnologyItem | null = null;
  selectedIcon: File | null = null;
  iconPreview: string | null = null;

  form = this.createEmptyForm();

  get activeCount(): number {
    return this.technologies.filter(x => x.isActive).length;
  }

  get inactiveCount(): number {
    return this.technologies.filter(x => !x.isActive).length;
  }

  ngOnInit(): void {
    this.loadTechnologies();
  }

  private createEmptyForm() {
    return {
      name: '',
      description: '',
      displayOrder: 1,
      isActive: true
    };
  }

  loadTechnologies(): void {
    this.loading = true;
    this.errorMessage = '';

    this.api.getAll().subscribe({
      next: (items) => {
        this.technologies = items ?? [];
        this.applyFilters();
        this.loading = false;
      },
      error: (error) => {
        this.loading = false;
        this.errorMessage =
          error?.error?.message ?? 'Failed to load technologies.';
      }
    });
  }

  applyFilters(): void {
    const search = this.searchText.trim().toLowerCase();

    this.filteredTechnologies = this.technologies.filter(item => {
      const matchesSearch =
        item.name.toLowerCase().includes(search) ||
        item.slug.toLowerCase().includes(search) ||
        (item.description ?? '').toLowerCase().includes(search);

      const matchesStatus =
        this.statusFilter === 'all' ||
        (this.statusFilter === 'active' && item.isActive) ||
        (this.statusFilter === 'inactive' && !item.isActive);

      return matchesSearch && matchesStatus;
    });
  }

  openCreateForm(): void {
    this.isEditMode = false;
    this.selectedTechnology = null;
    this.selectedIcon = null;
    this.iconPreview = null;
    this.form = this.createEmptyForm();
    this.form.displayOrder = this.technologies.length + 1;
    this.clearMessages();
    this.showForm = true;
  }

  openEditForm(item: TechnologyItem): void {
    this.isEditMode = true;
    this.selectedTechnology = item;
    this.selectedIcon = null;

    this.form = {
      name: item.name,
      description: item.description ?? '',
      displayOrder: item.displayOrder,
      isActive: item.isActive
    };

    this.iconPreview = item.iconUrl
      ? this.getIconUrl(item.iconUrl)
      : null;

    this.clearMessages();
    this.showForm = true;
  }

  onIconSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) {
      return;
    }

    const validExtension = /\.(png|jpe?g|webp|svg)$/i.test(file.name);

    if (!validExtension) {
      this.errorMessage =
        'Only PNG, JPG, JPEG, WEBP and SVG files are allowed.';
      input.value = '';
      return;
    }

    if (file.size > 2 * 1024 * 1024) {
      this.errorMessage = 'Icon size cannot exceed 2 MB.';
      input.value = '';
      return;
    }

    this.clearMessages();
    this.selectedIcon = file;

    const reader = new FileReader();

    reader.onload = () => {
      this.iconPreview = reader.result as string;
    };

    reader.readAsDataURL(file);
  }

  saveTechnology(): void {
    this.clearMessages();

    if (!this.form.name.trim()) {
      this.errorMessage = 'Technology name is required.';
      return;
    }

    if (
      !Number.isInteger(Number(this.form.displayOrder)) ||
      Number(this.form.displayOrder) < 0
    ) {
      this.errorMessage =
        'Display order must be a non-negative integer.';
      return;
    }

    this.saving = true;

    if (this.isEditMode && this.selectedTechnology) {
      const request: TechnologyUpdateRequest = {
        technologyId: this.selectedTechnology.technologyId,
        name: this.form.name.trim(),
        description: this.form.description.trim(),
        displayOrder: Number(this.form.displayOrder),
        isActive: this.form.isActive,
        iconFile: this.selectedIcon
      };

      this.api.update(request).subscribe({
        next: () => {
          this.saving = false;
          this.showForm = false;
          this.successMessage = 'Technology updated successfully.';
          this.loadTechnologies();
        },
        error: (error) => {
          this.saving = false;
          this.errorMessage =
            error?.error?.message ?? 'Failed to update technology.';
        }
      });

      return;
    }

    const request: TechnologyCreateRequest = {
      name: this.form.name.trim(),
      description: this.form.description.trim(),
      displayOrder: Number(this.form.displayOrder),
      iconFile: this.selectedIcon
    };

    this.api.create(request).subscribe({
      next: () => {
        this.saving = false;
        this.showForm = false;
        this.successMessage = 'Technology created successfully.';
        this.loadTechnologies();
      },
      error: (error) => {
        this.saving = false;
        this.errorMessage =
          error?.error?.message ?? 'Failed to create technology.';
      }
    });
  }

  toggleStatus(item: TechnologyItem): void {
    this.clearMessages();

    const request: TechnologyUpdateRequest = {
      technologyId: item.technologyId,
      name: item.name,
      description: item.description ?? '',
      displayOrder: item.displayOrder,
      isActive: !item.isActive,
      iconFile: null
    };

    this.api.update(request).subscribe({
      next: () => {
        this.successMessage =
          `Technology ${request.isActive ? 'activated' : 'deactivated'} successfully.`;
        this.loadTechnologies();
      },
      error: (error) => {
        this.errorMessage =
          error?.error?.message ?? 'Failed to update status.';
      }
    });
  }

  requestDelete(item: TechnologyItem): void {
    this.selectedTechnology = item;
    this.showDeleteDialog = true;
    this.clearMessages();
  }

  cancelDelete(): void {
    this.showDeleteDialog = false;
    this.selectedTechnology = null;
  }

  confirmDelete(): void {
    if (!this.selectedTechnology || this.deleting) {
      return;
    }

    this.deleting = true;
    const id = this.selectedTechnology.technologyId;

    this.api.delete(id).subscribe({
      next: () => {
        this.deleting = false;
        this.showDeleteDialog = false;
        this.selectedTechnology = null;
        this.successMessage = 'Technology deleted successfully.';
        this.loadTechnologies();
      },
      error: (error) => {
        this.deleting = false;
        this.errorMessage =
          error?.error?.message ?? 'Failed to delete technology.';
      }
    });
  }

  closeForm(): void {
    if (this.saving) {
      return;
    }

    this.showForm = false;
    this.selectedTechnology = null;
    this.selectedIcon = null;
    this.iconPreview = null;
    this.clearMessages();
  }

  getIconUrl(iconUrl: string): string {
    if (/^https?:\/\//i.test(iconUrl)) {
      return iconUrl;
    }

    const serverUrl = environment.apiBaseUrl.replace(/\/api\/?$/, '');

    return `${serverUrl}${iconUrl.startsWith('/') ? '' : '/'}${iconUrl}`;
  }

  trackById(_index: number, item: TechnologyItem): number {
    return item.technologyId;
  }

  private clearMessages(): void {
    this.errorMessage = '';
    this.successMessage = '';
  }
}
