// Core domain models - will be expanded as features are implemented

export interface User {
  id: string;
  email: string;
  name: string;
  avatarUrl?: string;
}

export interface ApiResponse<T> {
  data: T;
  status: number;
  message?: string;
}

export interface ApiError {
  status: number;
  error: string;
  message: string;
  details: string[];
}

export interface PaginatedResponse<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}
