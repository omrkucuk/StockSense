export interface Warehouse {
  id: string;
  name: string;
  location: string;
  isActive: boolean;
  totalProducts: number;
  totalStockValue: number;
}

export interface CreateWarehouseRequest {
  name: string;
  location: string;
  description?: string;
}
