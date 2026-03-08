import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import toast from "react-hot-toast";
import { purchaseRequestApi } from "../api/endpoints/purchaseRequestApi";

export const usePurchaseRequests = (params?: { pageNumber?: number; pageSize?: number }) => {
  return useQuery({
    queryKey: ["purchaseRequests", params],
    queryFn: () => purchaseRequestApi.getAll(params),
  });
};

export const useCreatePurchaseRequest = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: purchaseRequestApi.create,
    onSuccess: (response) => {
      if (response.success) {
        queryClient.invalidateQueries({ queryKey: ["purchaseRequests"] });
        queryClient.invalidateQueries({ queryKey: ["dashboard"] });
        toast.success("Purchase request created successfully.");
      } else {
        toast.error(response.message);
      }
    },
    onError: () => toast.error("Something went wrong."),
  });
};

export const useApprovePurchaseRequest = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => purchaseRequestApi.approve(id),
    onSuccess: (response) => {
      if (response.success) {
        queryClient.invalidateQueries({ queryKey: ["purchaseRequests"] });
        queryClient.invalidateQueries({ queryKey: ["dashboard"] });
        toast.success("Purchase request approved.");
      } else {
        toast.error(response.message);
      }
    },
    onError: () => toast.error("Something went wrong."),
  });
};

export const useRejectPurchaseRequest = () => {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (id: string) => purchaseRequestApi.reject(id),
    onSuccess: (response) => {
      if (response.success) {
        queryClient.invalidateQueries({ queryKey: ["purchaseRequests"] });
        queryClient.invalidateQueries({ queryKey: ["dashboard"] });
        toast.success("Purchase request rejected.");
      } else {
        toast.error(response.message);
      }
    },
    onError: () => toast.error("Something went wrong."),
  });
};
