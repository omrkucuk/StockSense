import type {
  CreateSupplierRequest,
  Supplier,
  UpdateSupplierRequest,
} from "./../../types/supplier.types";
import type { ApiResponse, PagedResult } from "../../types/common.types";
import axiosInstance from "../axiosInstance";

export const supplierApi = {
  getAll: async (params?: { pageNumber?: number; pageSize?: number; search?: string }) => {
    const response = await axiosInstance.get<ApiResponse<PagedResult<Supplier>>>("/suppliers", {
      params,
    });
    return response.data;
  },

  getById: async (id: string) => {
    const response = await axiosInstance.get<ApiResponse<Supplier>>(`/Suppliers/${id}`);
    return response.data;
  },

  create: async (data: CreateSupplierRequest) => {
    const response = await axiosInstance.post<ApiResponse<string>>("/suppliers", data);
    return response.data;
  },
  update: async (id: string, data: UpdateSupplierRequest) => {
    const response = await axiosInstance.put<ApiResponse<boolean>>(`/suppliers/${id}`, data);
    return response.data;
  },
  delete: async (id: string) => {
    const response = await axiosInstance.delete<ApiResponse<boolean>>(`/suppliers/${id}`);
    return response.data;
  },
};
