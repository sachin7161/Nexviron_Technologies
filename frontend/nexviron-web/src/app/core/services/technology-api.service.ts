import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';

import { environment } from '../environments/environment';
import {
  ApiResponse,
  TechnologyItem,
  TechnologyCreateRequest,
  TechnologyUpdateRequest
} from '../models/technology.model';

@Injectable({
  providedIn: 'root'
})
export class TechnologyApiService {
  private readonly http = inject(HttpClient);

  private readonly baseUrl =
    `${environment.apiBaseUrl}/Technologies`;

  // GET: api/Technologies
  getAll(): Observable<TechnologyItem[]> {
    return this.http
      .get<ApiResponse<TechnologyItem[]>>(this.baseUrl)
      .pipe(map(response => response.data ?? []));
  }

  // GET: api/Technologies/1
  getById(id: number): Observable<TechnologyItem> {
    return this.http
      .get<ApiResponse<TechnologyItem>>(`${this.baseUrl}/${id}`)
      .pipe(map(response => response.data));
  }

  // POST: api/Technologies
  create(request: TechnologyCreateRequest): Observable<TechnologyItem> {
    const formData = this.toFormData(request);

    return this.http
      .post<ApiResponse<TechnologyItem>>(this.baseUrl, formData)
      .pipe(map(response => response.data));
  }

  // PUT: api/Technologies/1
  update(request: TechnologyUpdateRequest): Observable<void> {
    const formData = this.toFormData(request);

    return this.http.put<void>(
      `${this.baseUrl}/${request.technologyId}`,
      formData
    );
  }

  // DELETE: api/Technologies/1
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  private toFormData(
    request: TechnologyCreateRequest | TechnologyUpdateRequest
  ): FormData {
    const formData = new FormData();

    formData.append('Name', request.name);
    formData.append('Description', request.description ?? '');
    formData.append('DisplayOrder', String(request.displayOrder));

    if ('technologyId' in request) {
      formData.append('TechnologyId', String(request.technologyId));
      formData.append('IsActive', String(request.isActive));
    }

    if (request.iconFile) {
      formData.append(
        'IconFile',
        request.iconFile,
        request.iconFile.name
      );
    }

    return formData;
  }
}