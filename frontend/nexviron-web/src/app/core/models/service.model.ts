
export interface ServiceItem {
  serviceId: number;
  title: string;
  description: string;
  icon: string;
  isActive: boolean;
}

export interface ServiceCreateRequest {
  title: string;
  description: string;
  icon: string;
  isActive: boolean;
}

export interface ServiceUpdateRequest extends ServiceCreateRequest {
  serviceId: number;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors: string[];
}
