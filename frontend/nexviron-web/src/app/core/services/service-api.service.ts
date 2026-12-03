
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';

import { environment } from '../environments/environment';
import {
  ApiResponse,
  ServiceItem,
  ServiceCreateRequest,
  ServiceUpdateRequest
} from '../models/service.model';

@Injectable({
  providedIn: 'root'
})
export class ServiceApiService {
  private readonly apiUrl = `${environment.apiBaseUrl}/Services`;

  constructor(private readonly http: HttpClient) {}

  getAll(): Observable<ServiceItem[]> {
    return this.http
      .get<ApiResponse<ServiceItem[]>>(this.apiUrl)
      .pipe(map(response => response.data ?? []));
  }

  getById(id: number): Observable<ServiceItem> {
    return this.http
      .get<ApiResponse<ServiceItem>>(`${this.apiUrl}/${id}`)
      .pipe(map(response => response.data));
  }

  create(request: ServiceCreateRequest): Observable<ServiceItem> {
    const formData = this.toFormData(request);

    return this.http
      .post<ApiResponse<ServiceItem>>(this.apiUrl, formData)
      .pipe(map(response => response.data));
  }

  update(request: ServiceUpdateRequest): Observable<void> {
    const formData = this.toFormData(request);

    return this.http.put<ApiResponse<unknown>>(
      `${this.apiUrl}/${request.serviceId}`,
      formData
    ).pipe(map(() => undefined));
  }

  delete(id: number): Observable<void> {
    return this.http.delete<ApiResponse<unknown>>(
      `${this.apiUrl}/${id}`
    ).pipe(map(() => undefined));
  }

  private toFormData(
    request: ServiceCreateRequest | ServiceUpdateRequest
  ): FormData {
    const formData = new FormData();

    if ('serviceId' in request) {
      formData.append('ServiceId', String(request.serviceId));
    }

    formData.append('Title', request.title);
    formData.append('Description', request.description);
    formData.append('Icon', request.icon);
    formData.append('IsActive', String(request.isActive));

    return formData;
  }
}
