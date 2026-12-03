export interface RegisterOwnerRequest {
    firstName: string;
    lastName: string;
    email: string;
    password: string;
    salonName: string;
}

export interface RegisterOwnerResponse {
    userId: string;
    salonId: string;
    accessToken: string;
    refreshToken: string;
}

export interface LoginRequest {
    email: string;
    password: string;
}

export interface LoginResponse {
    userId: string;
    salonId: string | null;
    accessToken: string;
    refreshToken: string;
}

export interface RefreshTokenRequest {
    refreshToken: string;
}

export interface RefreshTokenResponse {
    accessToken: string;
    refreshToken: string;
}

export interface LogoutRequest {
    refreshToken: string;
}

export interface CurrentUserResponse {
    userId: string;
    isAuthenticated: boolean;
    roles: string[];
    salonId: string;
}
