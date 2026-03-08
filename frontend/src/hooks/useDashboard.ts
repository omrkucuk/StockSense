import { useQuery } from "@tanstack/react-query";
import { dashboardApi } from "../api/endpoints/dashboardApi";

export const useDashboardSummary = () => {
  return useQuery({
    queryKey: ["dashboard", "summary"],
    queryFn: () => dashboardApi.getSummary(),
  });
};

export const useTopMovingProducts = (top: number = 5) => {
  return useQuery({
    queryKey: ["dashboard", "top-moving", top],
    queryFn: () => dashboardApi.getTopMovingProducts(top),
  });
};

export const useMonthlyMovements = () => {
  return useQuery({
    queryKey: ["dashboard", "monthly-movements"],
    queryFn: () => dashboardApi.getMonthlyMovements(),
  });
};
