import type { ApiResponse, PagedResult } from "../../types/common.types";
import type {
  CreateStockMovementRequest,
  StockMovement,
  StockMovementParams,
} from "../../types/stockMovement.types";
import axiosInstance from "../axiosInstance";

export const stockMovementApi = {
  getAll: async (params?: StockMovementParams) => {
    const response = await axiosInstance.get<ApiResponse<PagedResult<StockMovement>>>(
      "/stockmovements",
      { params },
    );
    return response.data;
  },
  create: async (data: CreateStockMovementRequest) => {
    const response = await axiosInstance.post<ApiResponse<string>>("/stockmovements", data);
    return response.data;
  },
};
