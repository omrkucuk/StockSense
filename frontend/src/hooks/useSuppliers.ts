import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { supplierApi } from "../api/endpoints/supplierApi";
import type { CreateSupplierRequest, UpdateSupplierRequest } from "../types/supplier.types";
import toast from "react-hot-toast";

export const useSuppliers = (params?: {
  pageNumber?: number;
  pageSize?: number;
  search?: string;
}) => {
  return useQuery({
    queryKey: ["suppliers", params],
    queryFn: () => supplierApi.getAll(params),
  });
};

export const useCreateSupplier = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (data: CreateSupplierRequest) => supplierApi.create(data),
    onSuccess: (response) => {
      if (response.success) {
        queryClient.invalidateQueries({ queryKey: ["suppliers"] });
        toast.success("Supplier created successfully.");
      } else {
        toast.error(response.message);
      }
    },
    onError: () => toast.error("Something went wrong."),
  });
};

export const useUpdateSupplier = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: UpdateSupplierRequest }) =>
      supplierApi.update(id, data),
    onSuccess: (response) => {
      if (response.success) {
        queryClient.invalidateQueries({ queryKey: ["suppliers"] });
        toast.success("Supplier updated successfully.");
      } else {
        toast.error(response.message);
      }
    },
    onError: () => toast.error("Something went wrong."),
  });
};

export const useDeleteSupplier = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => supplierApi.delete(id),
    onSuccess: (response) => {
      if (response.success) {
        queryClient.invalidateQueries({ queryKey: ["suppliers"] });
        toast.success("Supplier deleted successfully.");
      } else {
        toast.error(response.message);
      }
    },
    onError: () => toast.error("Something went wrong."),
  });
};
