
export interface ServiceResponse {
    id: string;
    serviceCategoryId: string;
    name: string;
    description: string | null;
    price: number;
    durationMinutes: number;
    isActive: boolean;
    createdAt: string;
}

export interface CreateServiceRequest {
    serviceCategoryId: string;
    name: string;
    description: string | null;
    price: number;
    durationMinutes: number;
}

export interface UpdateServiceRequest {
    serviceCategoryId: string;
    name: string;
    description: string | null;
    price: number;
    durationMinutes: number;
}
