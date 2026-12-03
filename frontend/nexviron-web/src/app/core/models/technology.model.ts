export interface TechnologyItem {
  technologyId: number;
  name: string;
  slug: string;
  description: string | null;
  iconUrl: string | null;
  displayOrder: number;
  isActive: boolean;
  createdAt: string;
  createdBy: string | null;
  updatedAt: string | null;
  updatedBy: string | null;
}

export interface TechnologyCreateRequest {
  name: string;
  description: string;
  displayOrder: number;
  iconFile: File | null;
}

export interface TechnologyUpdateRequest
  extends TechnologyCreateRequest {
  technologyId: number;
  isActive: boolean;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors: string[] | Record<string, string[]>;
}