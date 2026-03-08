import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { stockMovementApi } from "../api/endpoints/stockMovementApi";
import type { CreateStockMovementRequest, StockMovementParams } from "../types/stockMovement.types";
import toast from "react-hot-toast";

export const useStockMovements = (params?: StockMovementParams) => {
  return useQuery({
    queryKey: ["stockMovements", params],
    queryFn: () => stockMovementApi.getAll(params),
  });
};

export const useCreateStockMovement = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (data: CreateStockMovementRequest) => stockMovementApi.create(data),
    onSuccess: (response) => {
      if (response.success) {
        queryClient.invalidateQueries({ queryKey: ["stockMovements"] });
        queryClient.invalidateQueries({ queryKey: ["products"] });
        queryClient.invalidateQueries({ queryKey: ["dashboard"] });
        toast.success("Stock movement created successfully.");
      } else {
        toast.error(response.message);
      }
    },
    onError: (error: any) => {
      toast.error(error?.response?.data?.message ?? "Something went wrong.");
    },
  });
};
