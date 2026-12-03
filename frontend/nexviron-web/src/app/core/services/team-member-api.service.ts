
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';

import { environment } from '../environments/environment';

import {
  ApiResponse,
  TeamMemberItem,
  TeamMemberCreateRequest,
  TeamMemberUpdateRequest
} from '../models/team-member.model';

@Injectable({
  providedIn: 'root'
})
export class TeamMemberApiService {
  private readonly http = inject(HttpClient);

  private readonly baseUrl =
    `${environment.apiBaseUrl}/TeamMembers`;

  // GET: api/TeamMembers/admin/all
  getAllForAdmin(): Observable<TeamMemberItem[]> {
    return this.http
      .get<ApiResponse<TeamMemberItem[]>>(
        `${this.baseUrl}/admin/all`
      )
      .pipe(map(response => response.data ?? []));
  }

  // GET: api/TeamMembers/1
  getById(id: number): Observable<TeamMemberItem> {
    return this.http
      .get<ApiResponse<TeamMemberItem>>(
        `${this.baseUrl}/${id}`
      )
      .pipe(map(response => response.data));
  }

  // POST: api/TeamMembers
  create(
    request: TeamMemberCreateRequest
  ): Observable<TeamMemberItem> {
    const formData = this.toFormData(request);

    return this.http
      .post<ApiResponse<TeamMemberItem>>(
        this.baseUrl,
        formData
      )
      .pipe(map(response => response.data));
  }

  // PUT: api/TeamMembers/1
  update(
    request: TeamMemberUpdateRequest
  ): Observable<void> {
    const formData = this.toFormData(request);

    return this.http.put<void>(
      `${this.baseUrl}/${request.teamMemberId}`,
      formData
    );
  }

  // DELETE: api/TeamMembers/1
  delete(id: number): Observable<void> {
    return this.http.delete<void>(
      `${this.baseUrl}/${id}`
    );
  }

  private toFormData(
    request: TeamMemberCreateRequest | TeamMemberUpdateRequest
  ): FormData {
    const formData = new FormData();

    formData.append('FullName', request.fullName);
    formData.append('Designation', request.designation);
    formData.append('ShortBio', request.shortBio ?? '');
    formData.append('Email', request.email ?? '');
    formData.append('LinkedInUrl', request.linkedInUrl ?? '');
    formData.append('GitHubUrl', request.gitHubUrl ?? '');
    formData.append('DisplayOrder', String(request.displayOrder));

    if ('teamMemberId' in request) {
      formData.append(
        'TeamMemberId',
        String(request.teamMemberId)
      );

      formData.append(
        'IsActive',
        String(request.isActive)
      );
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
