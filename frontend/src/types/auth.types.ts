export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
}

export interface AuthResponse {
  accessToken: string;
  expiresAt: string;
  role: string;
  fullName: string;
  email: string;
}

export interface User {
  email: string;
  fullName: string;
  role: string;
}
