
import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';

//import { environment } from '../../../environments/environment';
import { environment } from '../../../core/environments/environment';

import {
  TeamMemberItem,
  TeamMemberCreateRequest,
  TeamMemberUpdateRequest
} from '../../../core/models/team-member.model';

import { TeamMemberApiService } from '../../../core/services/team-member-api.service';

@Component({
  selector: 'app-team-members',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './team-members.html',
  styleUrl: './team-members.scss'
})
export class TeamMembers implements OnInit {
  private readonly api = inject(TeamMemberApiService);

  teamMembers: TeamMemberItem[] = [];
  filteredMembers: TeamMemberItem[] = [];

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

  selectedMember: TeamMemberItem | null = null;
  selectedImage: File | null = null;
  imagePreview: string | null = null;

  form = this.createEmptyForm();

  get activeCount(): number {
    return this.teamMembers.filter(x => x.isActive).length;
  }

  get inactiveCount(): number {
    return this.teamMembers.filter(x => !x.isActive).length;
  }

  ngOnInit(): void {
    this.loadTeamMembers();
  }

  private createEmptyForm() {
    return {
      fullName: '',
      designation: '',
      shortBio: '',
      email: '',
      linkedInUrl: '',
      gitHubUrl: '',
      displayOrder: 1,
      isActive: true
    };
  }

  loadTeamMembers(): void {
    this.loading = true;
    this.errorMessage = '';

    this.api.getAllForAdmin().subscribe({
      next: (items) => {
        this.teamMembers = items ?? [];
        this.applyFilters();
        this.loading = false;
      },
      error: (error) => {
        this.loading = false;
        this.errorMessage =
          error?.error?.message ??
          'Failed to load team members.';
      }
    });
  }

  applyFilters(): void {
    const search = this.searchText.trim().toLowerCase();

    this.filteredMembers = this.teamMembers.filter(member => {
      const matchesSearch =
        member.fullName.toLowerCase().includes(search) ||
        member.designation.toLowerCase().includes(search) ||
        (member.email ?? '').toLowerCase().includes(search) ||
        (member.shortBio ?? '').toLowerCase().includes(search);

      const matchesStatus =
        this.statusFilter === 'all' ||
        (this.statusFilter === 'active' && member.isActive) ||
        (this.statusFilter === 'inactive' && !member.isActive);

      return matchesSearch && matchesStatus;
    });
  }

  openCreateForm(): void {
    this.isEditMode = false;
    this.selectedMember = null;
    this.selectedImage = null;
    this.imagePreview = null;

    this.form = this.createEmptyForm();
    this.form.displayOrder = this.teamMembers.length + 1;

    this.clearMessages();
    this.showForm = true;
  }

  openEditForm(member: TeamMemberItem): void {
    this.isEditMode = true;
    this.selectedMember = member;
    this.selectedImage = null;

    this.form = {
      fullName: member.fullName,
      designation: member.designation,
      shortBio: member.shortBio ?? '',
      email: member.email ?? '',
      linkedInUrl: member.linkedInUrl ?? '',
      gitHubUrl: member.gitHubUrl ?? '',
      displayOrder: member.displayOrder,
      isActive: member.isActive
    };

    this.imagePreview = member.imageUrl
      ? this.getImageUrl(member.imageUrl)
      : null;

    this.clearMessages();
    this.showForm = true;
  }

  onImageSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) {
      return;
    }

    const validExtension = /\.(jpg|jpeg|png|webp)$/i.test(file.name);

    if (!validExtension) {
      this.errorMessage =
        'Only JPG, JPEG, PNG and WEBP images are allowed.';
      input.value = '';
      return;
    }

    if (file.size > 2 * 1024 * 1024) {
      this.errorMessage = 'Image size cannot exceed 2 MB.';
      input.value = '';
      return;
    }

    this.clearMessages();
    this.selectedImage = file;

    const reader = new FileReader();

    reader.onload = () => {
      this.imagePreview = reader.result as string;
    };

    reader.readAsDataURL(file);
  }

  saveMember(): void {
    this.clearMessages();

    if (!this.form.fullName.trim()) {
      this.errorMessage = 'Full name is required.';
      return;
    }

    if (!this.form.designation.trim()) {
      this.errorMessage = 'Designation is required.';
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

    if (this.form.email && !/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(this.form.email)) {
      this.errorMessage = 'Enter a valid email address.';
      return;
    }

    this.saving = true;

    if (this.isEditMode && this.selectedMember) {
      const request: TeamMemberUpdateRequest = {
        teamMemberId: this.selectedMember.teamMemberId,
        fullName: this.form.fullName.trim(),
        designation: this.form.designation.trim(),
        shortBio: this.form.shortBio.trim(),
        email: this.form.email.trim(),
        linkedInUrl: this.form.linkedInUrl.trim(),
        gitHubUrl: this.form.gitHubUrl.trim(),
        displayOrder: Number(this.form.displayOrder),
        isActive: this.form.isActive,
        imageFile: this.selectedImage
      };

      this.api.update(request).subscribe({
        next: () => {
          this.saving = false;
          this.showForm = false;
          this.successMessage = 'Team member updated successfully.';
          this.loadTeamMembers();
        },
        error: (error) => {
          this.saving = false;
          this.errorMessage =
            error?.error?.message ??
            'Failed to update team member.';
        }
      });

      return;
    }

    const request: TeamMemberCreateRequest = {
      fullName: this.form.fullName.trim(),
      designation: this.form.designation.trim(),
      shortBio: this.form.shortBio.trim(),
      email: this.form.email.trim(),
      linkedInUrl: this.form.linkedInUrl.trim(),
      gitHubUrl: this.form.gitHubUrl.trim(),
      displayOrder: Number(this.form.displayOrder),
      imageFile: this.selectedImage
    };

    this.api.create(request).subscribe({
      next: () => {
        this.saving = false;
        this.showForm = false;
        this.successMessage = 'Team member created successfully.';
        this.loadTeamMembers();
      },
      error: (error) => {
        this.saving = false;
        this.errorMessage =
          error?.error?.message ??
          'Failed to create team member.';
      }
    });
  }

  toggleStatus(member: TeamMemberItem): void {
    this.clearMessages();

    const request: TeamMemberUpdateRequest = {
      teamMemberId: member.teamMemberId,
      fullName: member.fullName,
      designation: member.designation,
      shortBio: member.shortBio ?? '',
      email: member.email ?? '',
      linkedInUrl: member.linkedInUrl ?? '',
      gitHubUrl: member.gitHubUrl ?? '',
      displayOrder: member.displayOrder,
      isActive: !member.isActive,
      imageFile: null
    };

    this.api.update(request).subscribe({
      next: () => {
        this.successMessage =
          `Team member ${request.isActive ? 'activated' : 'deactivated'} successfully.`;
        this.loadTeamMembers();
      },
      error: (error) => {
        this.errorMessage =
          error?.error?.message ??
          'Failed to update team member status.';
      }
    });
  }

  requestDelete(member: TeamMemberItem): void {
    this.selectedMember = member;
    this.showDeleteDialog = true;
    this.clearMessages();
  }

  cancelDelete(): void {
    if (this.deleting) {
      return;
    }

    this.showDeleteDialog = false;
    this.selectedMember = null;
  }

  confirmDelete(): void {
    if (!this.selectedMember || this.deleting) {
      return;
    }

    this.deleting = true;

    const id = this.selectedMember.teamMemberId;

    this.api.delete(id).subscribe({
      next: () => {
        this.deleting = false;
        this.showDeleteDialog = false;
        this.selectedMember = null;
        this.successMessage = 'Team member deleted successfully.';
        this.loadTeamMembers();
      },
      error: (error) => {
        this.deleting = false;
        this.errorMessage =
          error?.error?.message ??
          'Failed to delete team member.';
        this.showDeleteDialog = false;
      }
    });
  }

  closeForm(): void {
    if (this.saving) {
      return;
    }

    this.showForm = false;
    this.selectedMember = null;
    this.selectedImage = null;
    this.imagePreview = null;
    this.clearMessages();
  }

  getImageUrl(imageUrl: string): string {
    if (/^https?:\/\//i.test(imageUrl)) {
      return imageUrl;
    }

    const serverUrl = environment.apiBaseUrl.replace(/\/api\/?$/, '');

    return `${serverUrl}${imageUrl.startsWith('/') ? '' : '/'}${imageUrl}`;
  }

  trackById(_index: number, member: TeamMemberItem): number {
    return member.teamMemberId;
  }

  private clearMessages(): void {
    this.errorMessage = '';
    this.successMessage = '';
  }
}
