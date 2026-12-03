import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { RouterLink } from '@angular/router';
import { environment } from '../../../core/environments/environment';

@Component({
  selector: 'app-services',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './services.html',
  styleUrl: './services.scss'
})
export class Services implements OnInit {

  services: any[] = [];
  loading = true;
  errorMessage = '';

  private readonly apiUrl = `${environment.apiBaseUrl}/Services`;

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.loadServices();
  }

  loadServices(): void {
    this.loading = true;

    this.http.get<any>(this.apiUrl).subscribe({
      next: response => {
        this.services = response?.data ?? [];
        this.loading = false;
      },
      error: error => {
        console.error('Services loading failed:', error);
        this.errorMessage = 'Unable to load services at the moment.';
        this.loading = false;
      }
    });
  }

  trackById(index: number, item: any): number {
    return item.serviceId ?? index;
  }
}