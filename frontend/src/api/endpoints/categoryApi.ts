import type {
  Category,
  CreateCategoryRequest,
  UpdateCategoryRequest,
} from "../../types/category.types";
import type { ApiResponse } from "../../types/common.types";
import axiosInstance from "../axiosInstance";

export const categoryApi = {
  getAll: async () => {
    const response = await axiosInstance.get<ApiResponse<Category[]>>("/Categories");
    return response.data;
  },

  getById: async (id: string) => {
    const response = await axiosInstance.get<ApiResponse<Category>>(`/Categories/${id}`);
    return response.data;
  },

  create: async (data: CreateCategoryRequest) => {
    const response = await axiosInstance.post<ApiResponse<string>>("/Categories", data);
    return response.data;
  },
  update: async (id: string, data: UpdateCategoryRequest) => {
    const response = await axiosInstance.put<ApiResponse<boolean>>(`/Categories/${id}`, data);
    return response.data;
  },
  delete: async (id: string) => {
    const response = await axiosInstance.delete<ApiResponse<boolean>>(`/Categories/${id}`);
    return response.data;
  },
};
