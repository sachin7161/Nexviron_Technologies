import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';

import {
  ApiResponse,
  Testimonial,
  TestimonialCreate,
  TestimonialUpdate
} from '../models/testimonial.model';

@Injectable({
  providedIn: 'root'
})
export class TestimonialApiService {

  private readonly apiUrl = `${environment.apiBaseUrl}/Testimonials`;

  constructor(private http: HttpClient) {}

  getAllForAdmin(): Observable<ApiResponse<Testimonial[]>> {
    return this.http.get<ApiResponse<Testimonial[]>>(
      `${this.apiUrl}/admin/all`
    );
  }

  getById(id: number): Observable<ApiResponse<Testimonial>> {
    return this.http.get<ApiResponse<Testimonial>>(
      `${this.apiUrl}/${id}`
    );
  }

  create(dto: TestimonialCreate): Observable<ApiResponse<Testimonial>> {
    const formData = this.toFormData(dto);

    return this.http.post<ApiResponse<Testimonial>>(
      this.apiUrl,
      formData
    );
  }

  update(dto: TestimonialUpdate): Observable<ApiResponse<object>> {
    const formData = this.toFormData(dto);

    formData.append('TestimonialId', dto.testimonialId.toString());
    formData.append('IsApproved', dto.isApproved.toString());
    formData.append('IsActive', dto.isActive.toString());

    return this.http.put<ApiResponse<object>>(
      `${this.apiUrl}/${dto.testimonialId}`,
      formData
    );
  }

  delete(id: number): Observable<ApiResponse<object>> {
    return this.http.delete<ApiResponse<object>>(
      `${this.apiUrl}/${id}`
    );
  }

  private toFormData(
    dto: TestimonialCreate | TestimonialUpdate
  ): FormData {
    const formData = new FormData();

    formData.append('CustomerName', dto.customerName);
    formData.append('Designation', dto.designation || '');
    formData.append('CompanyName', dto.companyName || '');
    formData.append('Review', dto.review);
    formData.append('Rating', dto.rating.toString());
    formData.append('DisplayOrder', dto.displayOrder.toString());

    if (dto.imageFile) {
      formData.append('ImageFile', dto.imageFile);
    }

    return formData;
  }
}