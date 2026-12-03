
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { ServiceApiService } from '../../../core/services/service-api.service';
import {
  ServiceItem,
  ServiceCreateRequest,
  ServiceUpdateRequest
} from '../../../core/models/service.model';

@Component({
  selector: 'app-admin-services',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './services.html',
  styleUrl: './services.scss'
})
export class AdminServices implements OnInit {
  searchText = '';
  statusFilter: 'all' | 'active' | 'inactive' = 'all';

  isFormOpen = false;
  isEditing = false;
  isLoading = false;
  showDeleteConfirmation = false;

  errorMessage = '';
  successMessage = '';

  selectedService: ServiceItem | null = null;
  services: ServiceItem[] = [];

  form = {
    title: '',
    description: '',
    icon: 'code',
    isActive: true
  };

  constructor(
    private readonly serviceApi: ServiceApiService
  ) {}

  ngOnInit(): void {
    this.loadServices();
  }

  // Search and status filtering
  get filteredServices(): ServiceItem[] {
    const query = this.searchText.trim().toLowerCase();

    return this.services.filter(service => {
      const title = service.title ?? '';
      const description = service.description ?? '';

      const matchesSearch =
        title.toLowerCase().includes(query) ||
        description.toLowerCase().includes(query);

      const matchesStatus =
        this.statusFilter === 'all' ||
        (this.statusFilter === 'active' && service.isActive) ||
        (this.statusFilter === 'inactive' && !service.isActive);

      return matchesSearch && matchesStatus;
    });
  }

  get activeCount(): number {
    return this.services.filter(service => service.isActive).length;
  }

  get inactiveCount(): number {
    return this.services.filter(service => !service.isActive).length;
  }

  // Load services from backend
 
loadServices(): void {
  this.isLoading = true;
  this.errorMessage = '';

  this.serviceApi.getAll().subscribe({
    next: (response: any) => {
      console.log('API RESPONSE:', response);

      const records = Array.isArray(response)
        ? response
        : response?.data;

      this.services = Array.isArray(records) ? records : [];

      this.isLoading = false;

      console.log('SERVICES ARRAY:', this.services);
    },
    error: (error: any) => {
      console.error('API ERROR:', error);
      this.errorMessage = 'Services load failed.';
      this.isLoading = false;
    }
  });
}

  // Open create form
  openCreateForm(): void {
    this.isEditing = false;
    this.selectedService = null;
    this.errorMessage = '';
    this.successMessage = '';

    this.form = {
      title: '',
      description: '',
      icon: 'code',
      isActive: true
    };

    this.isFormOpen = true;
  }

  // Open edit form
  openEditForm(service: ServiceItem): void {
    this.isEditing = true;
    this.selectedService = service;
    this.errorMessage = '';
    this.successMessage = '';

    this.form = {
      title: service.title ?? '',
      description: service.description ?? '',
      icon: service.icon ?? 'code',
      isActive: service.isActive
    };

    this.isFormOpen = true;
  }

  closeForm(): void {
    if (this.isLoading) {
      return;
    }

    this.isFormOpen = false;
    this.errorMessage = '';
  }

  // Create or update service
  saveService(): void {
    this.errorMessage = '';
    this.successMessage = '';

    const title = this.form.title.trim();
    const description = this.form.description.trim();

    if (!title || !description) {
      this.errorMessage =
        'Service title and description are required.';
      return;
    }

    const request: ServiceCreateRequest = {
      title,
      description,
      icon: this.form.icon,
      isActive: this.form.isActive
    };

    this.isLoading = true;

    if (this.isEditing && this.selectedService) {
      const updateRequest: ServiceUpdateRequest = {
        ...request,
        serviceId: this.selectedService.serviceId
      };

      this.serviceApi.update(updateRequest).subscribe({
        next: () => {
          this.isLoading = false;
          this.isFormOpen = false;
          this.successMessage = 'Service updated successfully.';
          this.loadServices();
        },
        error: (error: unknown) => {
          this.errorMessage = this.getErrorMessage(
            error,
            'Unable to update service.'
          );
          this.isLoading = false;
        }
      });

      return;
    }

    this.serviceApi.create(request).subscribe({
      next: () => {
        this.isLoading = false;
        this.isFormOpen = false;
        this.successMessage = 'Service created successfully.';
        this.loadServices();
      },
      error: (error: unknown) => {
        this.errorMessage = this.getErrorMessage(
          error,
          'Unable to create service.'
        );
        this.isLoading = false;
      }
    });
  }

  // Activate or deactivate service
  toggleServiceStatus(service: ServiceItem): void {
    if (this.isLoading) {
      return;
    }

    this.errorMessage = '';
    this.successMessage = '';

    const request: ServiceUpdateRequest = {
      serviceId: service.serviceId,
      title: service.title,
      description: service.description,
      icon: service.icon,
      isActive: !service.isActive
    };

    this.isLoading = true;

    this.serviceApi.update(request).subscribe({
      next: () => {
        this.isLoading = false;
        this.successMessage = service.isActive
          ? 'Service deactivated successfully.'
          : 'Service activated successfully.';

        this.loadServices();
      },
      error: (error: unknown) => {
        this.errorMessage = this.getErrorMessage(
          error,
          'Unable to update service status.'
        );
        this.isLoading = false;
      }
    });
  }

  // Request delete confirmation
  requestDelete(service: ServiceItem): void {
    this.selectedService = service;
    this.showDeleteConfirmation = true;
    this.errorMessage = '';
    this.successMessage = '';
  }

  cancelDelete(): void {
    if (this.isLoading) {
      return;
    }

    this.showDeleteConfirmation = false;
    this.selectedService = null;
  }

  // Delete through backend API
  confirmDelete(): void {
    if (!this.selectedService || this.isLoading) {
      return;
    }

    const serviceId = this.selectedService.serviceId;

    this.errorMessage = '';
    this.successMessage = '';
    this.isLoading = true;

    this.serviceApi.delete(serviceId).subscribe({
      next: () => {
        this.isLoading = false;
        this.showDeleteConfirmation = false;
        this.selectedService = null;
        this.successMessage = 'Service deleted successfully.';

        this.loadServices();
      },
      error: (error: unknown) => {
        this.errorMessage = this.getErrorMessage(
          error,
          'Unable to delete service.'
        );
        this.isLoading = false;
      }
    });
  }

  trackById(_: number, item: ServiceItem): number {
    return item.serviceId;
  }

  private getErrorMessage(
    error: unknown,
    fallback: string
  ): string {
    const apiError = error as {
      error?: {
        message?: string;
        title?: string;
        errors?: string[] | Record<string, string[]>;
      };
      message?: string;
    };

    const response = apiError?.error;

    if (response?.message) {
      return response.message;
    }

    if (response?.title) {
      return response.title;
    }

    if (response?.errors) {
      if (Array.isArray(response.errors)) {
        return response.errors.join(', ');
      }

      return Object.values(response.errors)
        .flat()
        .join(', ');
    }

    return apiError?.message ?? fallback;
  }
}
