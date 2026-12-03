
export interface JobPosition {
  jobPositionId: number;
  title: string;
  slug: string;
  department?: string | null;
  location?: string | null;
  employmentType: string;
  workMode: string;
  experience?: string | null;
  salaryRange?: string | null;
  shortDescription: string;
  description: string;
  requirements?: string | null;
  responsibilities?: string | null;
  displayOrder: number;
  isActive: boolean;
  createdAt: string;
  updatedAt?: string | null;
}

export interface JobApplication {
  jobApplicationId: number;
  jobPositionId: number;
  applicantName: string;
  email: string;
  phone: string;
  coverLetter?: string | null;
  resumeFileName: string;
  status: string;
  adminNotes?: string | null;
  appliedAt: string;
  updatedAt?: string | null;
}

export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors: string[];
}
