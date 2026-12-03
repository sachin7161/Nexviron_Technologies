import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../core/environments/environment';

@Component({
  selector: 'app-about',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './about.html',
  styleUrl: './about.scss'
})
export class About implements OnInit {

  private readonly apiUrl = environment.apiBaseUrl;

  teamMembers: any[] = [];
  testimonials: any[] = [];

  loading = true;

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.loadPublicContent();
  }

  loadPublicContent(): void {
    this.loading = true;

    this.http.get<any>(`${this.apiUrl}/TeamMembers`).subscribe({
      next: response => {
        this.teamMembers = response?.data ?? [];
      },
      error: error => {
        console.error('Team members loading failed:', error);
      }
    });

    this.http.get<any>(`${this.apiUrl}/Testimonials`).subscribe({
      next: response => {
        this.testimonials = response?.data ?? [];
        this.loading = false;
      },
      error: error => {
        console.error('Testimonials loading failed:', error);
        this.loading = false;
      }
    });
  }

  getImageUrl(imageUrl: string | null): string {
    if (!imageUrl) return '';

    if (imageUrl.startsWith('http')) return imageUrl;

    const baseUrl = this.apiUrl.replace(/\/api\/?$/, '');

    return `${baseUrl}${imageUrl.startsWith('/') ? '' : '/'}${imageUrl}`;
  }

  trackById(index: number, item: any): number {
    return item.teamMemberId ?? item.testimonialId ?? index;
  }
}