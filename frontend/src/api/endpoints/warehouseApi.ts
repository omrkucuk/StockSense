import type { ApiResponse } from "../../types/common.types";
import type { CreateWarehouseRequest, Warehouse } from "../../types/warehouse.types";
import axiosInstance from "../axiosInstance";

export const warehouseApi = {
  getAll: async () => {
    const response = await axiosInstance.get<ApiResponse<Warehouse[]>>("/warehouses");
    return response.data;
  },
  create: async (data: CreateWarehouseRequest) => {
    const response = await axiosInstance.post<ApiResponse<string>>("/warehouses", data);
    return response.data;
  },
};
