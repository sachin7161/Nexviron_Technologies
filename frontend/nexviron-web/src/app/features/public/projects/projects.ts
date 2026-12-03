import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { RouterLink } from '@angular/router';
import { environment } from '../../../core/environments/environment';
import { FormsModule } from '@angular/forms';

// imports मध्ये:

@Component({
  selector: 'app-projects',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './projects.html',
  styleUrl: './projects.scss'
})
export class Projects implements OnInit {

  projects: any[] = [];
  filteredProjects: any[] = [];

  loading = true;
  errorMessage = '';
  searchText = '';

  private readonly apiUrl = `${environment.apiBaseUrl}/Projects`;

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.loadProjects();
  }

  loadProjects(): void {
    this.loading = true;

    this.http.get<any>(this.apiUrl).subscribe({
      next: response => {
        this.projects = response?.data ?? [];
        this.filteredProjects = [...this.projects];
        this.loading = false;
      },
      error: error => {
        console.error('Projects loading failed:', error);
        this.errorMessage = 'Unable to load projects at the moment.';
        this.loading = false;
      }
    });
  }

  searchProjects(): void {
    const search = this.searchText.trim().toLowerCase();

    this.filteredProjects = this.projects.filter(project =>
      (project.title || project.name || '').toLowerCase().includes(search) ||
      (project.description || '').toLowerCase().includes(search)
    );
  }

  getImageUrl(imageUrl: string | null): string {
    if (!imageUrl) return '';

    if (imageUrl.startsWith('http')) return imageUrl;

    const baseUrl = environment.apiBaseUrl.replace(/\/api\/?$/, '');

    return `${baseUrl}${imageUrl.startsWith('/') ? '' : '/'}${imageUrl}`;
  }

  trackById(index: number, item: any): number {
    return item.projectId ?? index;
  }
}