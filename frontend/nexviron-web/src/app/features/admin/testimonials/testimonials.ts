import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { TestimonialApiService } from '../../../core/services/testimonial-api.service';

import {
  Testimonial,
  TestimonialCreate,
  TestimonialUpdate
} from '../../../core/models/testimonial.model';

import { environment } from '../../../core/environments/environment';

@Component({
  selector: 'app-testimonials',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './testimonials.html',
  styleUrl: './testimonials.scss'
})
export class Testimonials implements OnInit {

  testimonials: Testimonial[] = [];
  filteredTestimonials: Testimonial[] = [];

  loading = false;
  saving = false;

  showModal = false;
  isEditMode = false;

  searchText = '';
  selectedStatus = 'all';

  selectedImage: File | null = null;
  imagePreview: string | null = null;

  readonly apiBaseUrl = environment.apiBaseUrl.replace(/\/api\/?$/, '');

  form: TestimonialCreate & {
    testimonialId: number;
    isApproved: boolean;
    isActive: boolean;
  } = this.getEmptyForm();

  constructor(
    private testimonialService: TestimonialApiService
  ) {}

  ngOnInit(): void {
    this.loadTestimonials();
  }

  get totalCount(): number {
    return this.testimonials.length;
  }

  get approvedCount(): number {
    return this.testimonials.filter(x => x.isApproved).length;
  }

  get pendingCount(): number {
    return this.testimonials.filter(x => !x.isApproved).length;
  }

  get activeCount(): number {
    return this.testimonials.filter(x => x.isActive).length;
  }

  get inactiveCount(): number {
    return this.testimonials.filter(x => !x.isActive).length;
  }

  getEmptyForm() {
    return {
      testimonialId: 0,
      customerName: '',
      designation: '',
      companyName: '',
      review: '',
      rating: 5,
      displayOrder: 0,
      imageFile: null,
      isApproved: false,
      isActive: true
    };
  }

  loadTestimonials(): void {
    this.loading = true;

    this.testimonialService.getAllForAdmin().subscribe({
      next: response => {
        if (response.success) {
          this.testimonials = response.data ?? [];
          this.applyFilters();
        }
        this.loading = false;
      },
      error: error => {
        console.error('Testimonials loading failed:', error);
        alert(error.error?.message || 'Unable to load testimonials.');
        this.loading = false;
      }
    });
  }

  applyFilters(): void {
    const search = this.searchText.trim().toLowerCase();

    this.filteredTestimonials = this.testimonials.filter(item => {

      const matchesSearch =
        !search ||
        item.customerName.toLowerCase().includes(search) ||
        (item.companyName || '').toLowerCase().includes(search) ||
        item.review.toLowerCase().includes(search);

      let matchesStatus = true;

      switch (this.selectedStatus) {
        case 'approved':
          matchesStatus = item.isApproved;
          break;

        case 'pending':
          matchesStatus = !item.isApproved;
          break;

        case 'active':
          matchesStatus = item.isActive;
          break;

        case 'inactive':
          matchesStatus = !item.isActive;
          break;
      }

      return matchesSearch && matchesStatus;
    });
  }

  openAddModal(): void {
    this.isEditMode = false;
    this.form = this.getEmptyForm();
    this.selectedImage = null;
    this.imagePreview = null;
    this.showModal = true;
  }

  openEditModal(item: Testimonial): void {
    this.isEditMode = true;

    this.form = {
      testimonialId: item.testimonialId,
      customerName: item.customerName,
      designation: item.designation || '',
      companyName: item.companyName || '',
      review: item.review,
      rating: item.rating,
      displayOrder: item.displayOrder,
      imageFile: null,
      isApproved: item.isApproved,
      isActive: item.isActive
    };

    this.selectedImage = null;
    this.imagePreview = item.imageUrl
      ? this.getImageUrl(item.imageUrl)
      : null;

    this.showModal = true;
  }

  closeModal(): void {
    this.showModal = false;
    this.selectedImage = null;
    this.imagePreview = null;
  }

  onImageSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];

    if (!file) {
      return;
    }

    const allowedTypes = [
      'image/jpeg',
      'image/png',
      'image/webp'
    ];

    if (!allowedTypes.includes(file.type)) {
      alert('Only JPG, JPEG, PNG and WEBP images are allowed.');
      input.value = '';
      return;
    }

    if (file.size > 2 * 1024 * 1024) {
      alert('Image size cannot exceed 2 MB.');
      input.value = '';
      return;
    }

    this.selectedImage = file;
    this.form.imageFile = file;

    const reader = new FileReader();

    reader.onload = () => {
      this.imagePreview = reader.result as string;
    };

    reader.readAsDataURL(file);
  }

  removeImage(): void {
    this.selectedImage = null;
    this.form.imageFile = null;
    this.imagePreview = null;
  }

  setRating(rating: number): void {
    this.form.rating = rating;
  }

  saveTestimonial(): void {
    if (
      !this.form.customerName.trim() ||
      !this.form.review.trim()
    ) {
      alert('Customer name and review are required.');
      return;
    }

    if (this.form.rating < 1 || this.form.rating > 5) {
      alert('Rating must be between 1 and 5.');
      return;
    }

    this.saving = true;

    if (this.isEditMode) {
      const dto: TestimonialUpdate = {
        ...this.form,
        imageFile: this.selectedImage
      };

      this.testimonialService.update(dto).subscribe({
        next: response => {
          if (response.success) {
            alert(response.message || 'Testimonial updated successfully.');
            this.closeModal();
            this.loadTestimonials();
          }

          this.saving = false;
        },
        error: error => {
          console.error('Update testimonial failed:', error);
          alert(error.error?.message || 'Unable to update testimonial.');
          this.saving = false;
        }
      });

    } else {
      const dto: TestimonialCreate = {
        customerName: this.form.customerName,
        designation: this.form.designation,
        companyName: this.form.companyName,
        review: this.form.review,
        rating: this.form.rating,
        displayOrder: this.form.displayOrder,
        imageFile: this.selectedImage
      };

      this.testimonialService.create(dto).subscribe({
        next: response => {
          if (response.success) {
            alert(
              response.message ||
              'Testimonial created successfully. Approval is pending.'
            );

            this.closeModal();
            this.loadTestimonials();
          }

          this.saving = false;
        },
        error: error => {
          console.error('Create testimonial failed:', error);
          alert(error.error?.message || 'Unable to create testimonial.');
          this.saving = false;
        }
      });
    }
  }

  approveTestimonial(item: Testimonial): void {
    const message = item.isApproved
      ? 'Do you want to unapprove this testimonial?'
      : 'Do you want to approve this testimonial?';

    if (!confirm(message)) {
      return;
    }

    const dto: TestimonialUpdate = {
      testimonialId: item.testimonialId,
      customerName: item.customerName,
      designation: item.designation || '',
      companyName: item.companyName || '',
      review: item.review,
      rating: item.rating,
      displayOrder: item.displayOrder,
      imageFile: null,
      isApproved: !item.isApproved,
      isActive: item.isActive
    };

    this.testimonialService.update(dto).subscribe({
      next: response => {
        if (response.success) {
          this.loadTestimonials();
        }
      },
      error: error => {
        console.error('Approval update failed:', error);
        alert(error.error?.message || 'Unable to update approval status.');
      }
    });
  }

  toggleActive(item: Testimonial): void {
    const dto: TestimonialUpdate = {
      testimonialId: item.testimonialId,
      customerName: item.customerName,
      designation: item.designation || '',
      companyName: item.companyName || '',
      review: item.review,
      rating: item.rating,
      displayOrder: item.displayOrder,
      imageFile: null,
      isApproved: item.isApproved,
      isActive: !item.isActive
    };

    this.testimonialService.update(dto).subscribe({
      next: response => {
        if (response.success) {
          this.loadTestimonials();
        }
      },
      error: error => {
        console.error('Status update failed:', error);
        alert(error.error?.message || 'Unable to update status.');
      }
    });
  }

  deleteTestimonial(item: Testimonial): void {
    if (!confirm(`Delete testimonial from ${item.customerName}?`)) {
      return;
    }

    this.testimonialService.delete(item.testimonialId).subscribe({
      next: response => {
        if (response.success) {
          alert(response.message || 'Testimonial deleted successfully.');
          this.loadTestimonials();
        }
      },
      error: error => {
        console.error('Delete testimonial failed:', error);
        alert(error.error?.message || 'Unable to delete testimonial.');
      }
    });
  }

  getImageUrl(imageUrl: string | null): string {
    if (!imageUrl) {
      return '';
    }

    if (imageUrl.startsWith('http')) {
      return imageUrl;
    }

    return `${this.apiBaseUrl}${imageUrl.startsWith('/') ? '' : '/'}${imageUrl}`;
  }

  trackById(index: number, item: Testimonial): number {
    return item.testimonialId;
  }
}