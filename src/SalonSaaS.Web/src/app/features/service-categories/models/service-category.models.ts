export interface ServiceCategoryResponse {
  id: string;
  name: string;
  displayOrder: number;
  isActive: boolean;
  createdAt: string;
}

export interface CreateServiceCategoryRequest {
  name: string;
  displayOrder: number;
}

export interface UpdateServiceCategoryRequest {
  name: string;
  displayOrder: number;
}

export interface ChangeServiceCategoryStatusRequest {
  isActive: boolean;
}

export interface ChangeServiceCategoryStatusResponse {
  id: string;
  name: string;
  isActive: boolean;
}
