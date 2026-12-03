
export interface ProjectItem {
  projectId: number;
  title: string;
  slug: string;
  shortDescription: string | null;
  description: string | null;
  clientName: string | null;
  projectUrl: string | null;
  imageUrl: string | null;
  displayOrder: number;
  isFeatured: boolean;
  isActive: boolean;
  createdAt: string;
  createdBy: string | null;
  updatedAt: string | null;
  updatedBy: string | null;
}

export interface ProjectCreateRequest {
  title: string;
  shortDescription: string;
  description: string;
  clientName: string;
  projectUrl: string;
  displayOrder: number;
  isFeatured: boolean;
  imageFile: File | null;
}

export interface ProjectUpdateRequest extends ProjectCreateRequest {
  projectId: number;
  isActive: boolean;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors: string[] | Record<string, string[]>;
}
