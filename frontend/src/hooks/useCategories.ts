import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { categoryApi } from "../api/endpoints/categoryApi";
import type { CreateCategoryRequest, UpdateCategoryRequest } from "../types/category.types";
import toast from "react-hot-toast";

export const useCategories = () => {
  return useQuery({
    queryKey: ["categories"],
    queryFn: () => categoryApi.getAll(),
  });
};

export const useCreateCategory = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (data: CreateCategoryRequest) => categoryApi.create(data),
    onSuccess: (response) => {
      if (response.success) {
        queryClient.invalidateQueries({ queryKey: ["categories"] });
        toast.success("Category created successfully.");
      } else {
        toast.error(response.message);
      }
    },
    onError: () => toast.error("Something went wrong."),
  });
};

export const useUpdateCategory = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: ({ id, data }: { id: string; data: UpdateCategoryRequest }) =>
      categoryApi.update(id, data),
    onSuccess: (response) => {
      if (response.success) {
        queryClient.invalidateQueries({ queryKey: ["categories"] });
        toast.success("Category updated successfully.");
      } else {
        toast.error(response.message);
      }
    },
    onError: () => toast.error("Something went wrong."),
  });
};

export const useDeleteCategory = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => categoryApi.delete(id),
    onSuccess: (response) => {
      if (response.success) {
        queryClient.invalidateQueries({ queryKey: ["categories"] });
        toast.success("Category deleted successfully.");
      } else {
        toast.error(response.message);
      }
    },
    onError: () => toast.error("Something went wrong."),
  });
};
