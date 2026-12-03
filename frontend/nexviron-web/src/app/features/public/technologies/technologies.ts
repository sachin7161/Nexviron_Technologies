import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { RouterLink } from '@angular/router';
import { environment } from '../../../core/environments/environment';
import { FormsModule } from '@angular/forms';

// imports मध्ये:


@Component({
  selector: 'app-technologies',
  standalone: true,
 imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './technologies.html',
  styleUrl: './technologies.scss'
})
export class Technologies implements OnInit {

  technologies: any[] = [];
  filteredTechnologies: any[] = [];

  loading = true;
  errorMessage = '';
  searchText = '';

  private readonly apiUrl = `${environment.apiBaseUrl}/Technologies`;

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.loadTechnologies();
  }

  loadTechnologies(): void {
    this.loading = true;

    this.http.get<any>(this.apiUrl).subscribe({
      next: response => {
        this.technologies = response?.data ?? [];
        this.filteredTechnologies = [...this.technologies];
        this.loading = false;
      },
      error: error => {
        console.error('Technologies loading failed:', error);
        this.errorMessage = 'Unable to load technologies at the moment.';
        this.loading = false;
      }
    });
  }

  searchTechnologies(): void {
    const search = this.searchText.trim().toLowerCase();

    this.filteredTechnologies = this.technologies.filter(item =>
      (item.name || '').toLowerCase().includes(search) ||
      (item.description || '').toLowerCase().includes(search)
    );
  }

  getIconUrl(iconUrl: string | null): string {
    if (!iconUrl) return '';

    if (iconUrl.startsWith('http')) return iconUrl;

    const baseUrl = environment.apiBaseUrl.replace(/\/api\/?$/, '');

    return `${baseUrl}${iconUrl.startsWith('/') ? '' : '/'}${iconUrl}`;
  }

  trackById(index: number, item: any): number {
    return item.technologyId ?? index;
  }
}