
import { CommonModule } from '@angular/common';
import { Component, OnInit, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { RouterLink } from '@angular/router';
import { environment } from '../../../core/environments/environment';

interface JobPosition {
  jobPositionId: number;
  title: string;
  slug: string;
  department?: string | null;
  location?: string | null;
  employmentType: string;
  workMode: string;
  experience?: string | null;
  salaryRange?: string | null;
  shortDescription: string;
  isActive: boolean;
}

interface ApiResponse<T> {
  success: boolean;
  message?: string;
  data: T;
  errors?: string[];
}

@Component({
  selector: 'app-career',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './career.html',
  styleUrl: './career.scss'
})
export class Career implements OnInit {
  private http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiBaseUrl}/JobPositions`;

  jobs: JobPosition[] = [];
  loading = true;
  errorMessage = '';

  ngOnInit(): void {
    this.loadJobs();
  }

  loadJobs(): void {
    this.loading = true;
    this.errorMessage = '';

    this.http.get<ApiResponse<JobPosition[]>>(this.apiUrl).subscribe({
      next: (response) => {
        this.jobs = (response.data ?? []).filter(
          job => job.isActive
        );

        this.loading = false;
      },
      error: (error) => {
        console.error('Career API Error:', error);

        this.errorMessage =
          'We could not load career opportunities. Please try again.';

        this.loading = false;
      }
    });
  }
}
