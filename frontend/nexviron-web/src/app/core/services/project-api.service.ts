
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';

import {
  ApiResponse,
  ProjectItem,
  ProjectCreateRequest,
  ProjectUpdateRequest
} from '../models/project.model';

import { environment } from '../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ProjectApiService {
  private readonly http = inject(HttpClient);

  private readonly baseUrl: string =
    `${environment.apiBaseUrl}/Projects`;

  // GET: api/Projects
  getAll(): Observable<ProjectItem[]> {
    return this.http
      .get<ApiResponse<ProjectItem[]>>(this.baseUrl)
      .pipe(
        map(response => response.data ?? [])
      );
  }

  // GET: api/Projects/1
  getById(id: number): Observable<ProjectItem> {
    return this.http
      .get<ApiResponse<ProjectItem>>(`${this.baseUrl}/${id}`)
      .pipe(
        map(response => response.data)
      );
  }

  // POST: api/Projects
  create(request: ProjectCreateRequest): Observable<ProjectItem> {
    const formData = this.toFormData(request);

    return this.http
      .post<ApiResponse<ProjectItem>>(this.baseUrl, formData)
      .pipe(
        map(response => response.data)
      );
  }

  // PUT: api/Projects/1
  update(request: ProjectUpdateRequest): Observable<void> {
    const formData = this.toFormData(request);

    return this.http.put<void>(
      `${this.baseUrl}/${request.projectId}`,
      formData
    );
  }

  // DELETE: api/Projects/1
  delete(id: number): Observable<void> {
    return this.http.delete<void>(
      `${this.baseUrl}/${id}`
    );
  }

  // Convert request to multipart/form-data
  private toFormData(
    request: ProjectCreateRequest | ProjectUpdateRequest
  ): FormData {
    const formData = new FormData();

    formData.append('Title', request.title);
    formData.append('ShortDescription', request.shortDescription ?? '');
    formData.append('Description', request.description ?? '');
    formData.append('ClientName', request.clientName ?? '');
    formData.append('ProjectUrl', request.projectUrl ?? '');
    formData.append('DisplayOrder', String(request.displayOrder));
    formData.append('IsFeatured', String(request.isFeatured));

    if ('projectId' in request) {
      formData.append('ProjectId', String(request.projectId));
      formData.append('IsActive', String(request.isActive));
    }

    if (request.imageFile) {
      formData.append(
        'ImageFile',
        request.imageFile,
        request.imageFile.name
      );
    }

    return formData;
  }
}
