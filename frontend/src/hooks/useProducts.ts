import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { productApi } from "../api/endpoints/productApi";
import type {
  ProductParams,
  CreateProductRequest,
  UpdateProductRequest,
} from "../types/product.types";
import toast from "react-hot-toast";

export const useProducts = (params?: ProductParams) => {
  return useQuery({
    queryKey: ["products", params],
    queryFn: () => productApi.getAll(params),
  });
};

export const useProduct = (id: string) => {
  return useQuery({
    queryKey: ["products", id],
    queryFn: () => productApi.getById(id),
    enabled: !!id,
  });
};

export const useCreateProduct = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (data: CreateProductRequest) => productApi.create(data),
    onSuccess: (response) => {
      if (response.success) {
        queryClient.invalidateQueries({ queryKey: ["products"] });
        toast.success("Product created successfully.");
      } else {
        toast.error(response.message);
      }
    },
    onError: () => toast.error("Something went wrong."),
  });
};

export const useUpdateProduct = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: UpdateProductRequest }) =>
      productApi.update(id, data),
    onSuccess: (response) => {
      if (response.success) {
        queryClient.invalidateQueries({ queryKey: ["products"] });
        toast.success("Product updated successfully.");
      } else {
        toast.error(response.message);
      }
    },
    onError: () => toast.error("Something went wrong."),
  });
};

export const useDeleteProduct = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => productApi.delete(id),
    onSuccess: (response) => {
      if (response.success) {
        queryClient.invalidateQueries({ queryKey: ["products"] });
        toast.success("Product deleted successfully.");
      } else {
        toast.error(response.message);
      }
    },
    onError: () => toast.error("Something went wrong."),
  });
};
