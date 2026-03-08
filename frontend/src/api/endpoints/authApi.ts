import type { AuthResponse, LoginRequest, RegisterRequest } from "../../types/auth.types";
import type { ApiResponse } from "../../types/common.types";
import axiosInstance from "../axiosInstance";

export const authApi = {
  login: async (data: LoginRequest) => {
    const response = await axiosInstance.post<ApiResponse<AuthResponse>>("/Auth/login", data);
    return response.data;
  },

  register: async (data: RegisterRequest) => {
    const response = await axiosInstance.post<ApiResponse<string>>("/Auth/register", data);
    return response.data;
  },
};
