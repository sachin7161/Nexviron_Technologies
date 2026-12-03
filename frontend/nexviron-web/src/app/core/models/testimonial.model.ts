export interface Testimonial {
  testimonialId: number;
  customerName: string;
  designation: string | null;
  companyName: string | null;
  review: string;
  rating: number;
  imageUrl: string | null;
  isApproved: boolean;
  isActive: boolean;
  displayOrder: number;
  createdAt: string;
  updatedAt: string | null;
}

export interface TestimonialCreate {
  customerName: string;
  designation: string;
  companyName: string;
  review: string;
  rating: number;
  displayOrder: number;
  imageFile: File | null;
}

export interface TestimonialUpdate extends TestimonialCreate {
  testimonialId: number;
  isApproved: boolean;
  isActive: boolean;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors: string[];
}