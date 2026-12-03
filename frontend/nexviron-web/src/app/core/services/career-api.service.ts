
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { environment } from '../environments/environment';
import {
  ApiResponse,
  JobApplication,
  JobPosition
} from '../models/career.model';

@Injectable({
  providedIn: 'root'
})
export class CareerApiService {
  private readonly http = inject(HttpClient);

  private readonly apiUrl =
    `${environment.apiBaseUrl}/JobPositions`;

  private readonly applicationUrl =
    `${environment.apiBaseUrl}/JobApplications`;

  getAllJobs(): Observable<ApiResponse<JobPosition[]>> {
    return this.http.get<ApiResponse<JobPosition[]>>(
      this.apiUrl
    );
  }

  getJobBySlug(
    slug: string
  ): Observable<ApiResponse<JobPosition>> {
    return this.http.get<ApiResponse<JobPosition>>(
      `${this.apiUrl}/slug/${encodeURIComponent(slug)}`
    );
  }

  applyForJob(
    formData: FormData
  ): Observable<ApiResponse<JobApplication>> {
    return this.http.post<ApiResponse<JobApplication>>(
      this.applicationUrl,
      formData
    );
  }
}
