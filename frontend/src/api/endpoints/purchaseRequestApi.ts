import axiosInstance from "../axiosInstance";
import type { ApiResponse, PagedResult } from "../../types/common.types";
import type {
  PurchaseRequest,
  CreatePurchaseRequestRequest,
} from "../../types/purchaseRequest.types";

export const purchaseRequestApi = {
  getAll: async (params?: { pageNumber?: number; pageSize?: number }) => {
    const response = await axiosInstance.get<ApiResponse<PagedResult<PurchaseRequest>>>(
      "/purchaserequests",
      { params },
    );
    return response.data;
  },
  create: async (data: CreatePurchaseRequestRequest) => {
    const response = await axiosInstance.post<ApiResponse<string>>("/purchaserequests", data);
    return response.data;
  },
  approve: async (id: string) => {
    const response = await axiosInstance.put<ApiResponse<boolean>>(
      `/purchaserequests/${id}/approve`,
    );
    return response.data;
  },
  reject: async (id: string) => {
    const response = await axiosInstance.put<ApiResponse<boolean>>(
      `/purchaserequests/${id}/reject`,
      {},
    );
    return response.data;
  },
};
