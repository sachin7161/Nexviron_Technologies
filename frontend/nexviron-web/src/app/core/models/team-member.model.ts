
export interface TeamMemberItem {
  teamMemberId: number;
  fullName: string;
  designation: string;
  shortBio: string | null;
  email: string | null;
  linkedInUrl: string | null;
  gitHubUrl: string | null;
  imageUrl: string | null;
  displayOrder: number;
  isActive: boolean;
  createdAt: string;
  updatedAt: string | null;
}

export interface TeamMemberCreateRequest {
  fullName: string;
  designation: string;
  shortBio: string;
  email: string;
  linkedInUrl: string;
  gitHubUrl: string;
  displayOrder: number;
  imageFile: File | null;
}

export interface TeamMemberUpdateRequest
  extends TeamMemberCreateRequest {
  teamMemberId: number;
  isActive: boolean;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors: string[] | Record<string, string[]>;
}
