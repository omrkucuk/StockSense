export interface DashboardSummary {
  totalProducts: number;
  totalWarehouses: number;
  totalSuppliers: number;
  lowStockCount: number;
  pendingPurchaseRequests: number;
  totalStockValue: number;
}

export interface TopMovingProduct {
  productName: string;
  sku: string;
  totalQuantityIn: number;
  totalQuantityOut: number;
  totalMovements: number;
}

export interface MonthlyMovement {
  year: number;
  month: number;
  totalIn: number;
  totalOut: number;
}
