import type { ApiResponse, PagedResult } from "../../types/common.types";
import type {
  CreateProductRequest,
  Product,
  ProductParams,
  UpdateProductRequest,
} from "../../types/product.types";
import axiosInstance from "../axiosInstance";

export const productApi = {
  getAll: async (params?: ProductParams) => {
    const response = await axiosInstance.get<ApiResponse<PagedResult<Product>>>("/Products", {
      params,
    });
    return response.data;
  },

  getById: async (id: string) => {
    const response = await axiosInstance.get<ApiResponse<Product>>(`/Products/${id}`);
    return response.data;
  },

  create: async (data: CreateProductRequest) => {
    const response = await axiosInstance.post<ApiResponse<string>>("/Products", data);
    return response.data;
  },
  update: async (id: string, data: UpdateProductRequest) => {
    const response = await axiosInstance.put<ApiResponse<boolean>>(`/Products/${id}`, data);
    return response.data;
  },

  delete: async (id: string) => {
    const response = await axiosInstance.delete<ApiResponse<boolean>>(`/Products/${id}`);
    return response.data;
  },
};
