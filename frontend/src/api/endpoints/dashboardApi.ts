import type { ApiResponse } from "../../types/common.types";
import type {
  DashboardSummary,
  MonthlyMovement,
  TopMovingProduct,
} from "../../types/dashboard.types";
import axiosInstance from "../axiosInstance";

export const dashboardApi = {
  getSummary: async () => {
    const response = await axiosInstance.get<ApiResponse<DashboardSummary>>("/dashboard/summary");
    return response.data;
  },
  getTopMovingProducts: async (top: number = 5) => {
    const response = await axiosInstance.get<ApiResponse<TopMovingProduct[]>>(
      `/dashboard/top-moving-products?top=${top}`,
    );
    return response.data;
  },
  getMonthlyMovements: async () => {
    const response = await axiosInstance.get<ApiResponse<MonthlyMovement[]>>(
      "/dashboard/monthly-movements",
    );
    return response.data;
  },
};
