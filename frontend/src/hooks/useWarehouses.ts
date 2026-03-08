import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { warehouseApi } from "../api/endpoints/warehouseApi";
import type { CreateWarehouseRequest } from "../types/warehouse.types";
import toast from "react-hot-toast";

export const useWarehouses = () => {
  return useQuery({
    queryKey: ["warehouses"],
    queryFn: () => warehouseApi.getAll(),
  });
};

export const useCreateWarehouse = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (data: CreateWarehouseRequest) => warehouseApi.create(data),
    onSuccess: (response) => {
      if (response.success) {
        queryClient.invalidateQueries({ queryKey: ["warehouses"] });
        toast.success("Warehouse created successfully.");
      } else {
        toast.error(response.message);
      }
    },
    onError: () => toast.error("Something went wrong."),
  });
};
