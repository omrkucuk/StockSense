export const MovementType = {
  StockIn: 1,
  StockOut: 2,
  Transfer: 3,
  Adjustment: 4,
} as const;

export type MovementType = (typeof MovementType)[keyof typeof MovementType];

export interface StockMovement {
  id: string;
  productName: string;
  warehouseName: string;
  movementType: MovementType;
  quantity: number;
  unitPrice: number;
  totalPrice: number;
  referenceNo?: string;
  note?: string;
  createdBy: string;
  createdAt: string;
}

export interface CreateStockMovementRequest {
  productId: string;
  warehouseId: string;
  movementType: MovementType;
  quantity: number;
  unitPrice: number;
  referenceNo?: string;
  note?: string;
}

export interface StockMovementParams {
  pageNumber?: number;
  pageSize?: number;
  productId?: string;
  warehouseId?: string;
  movementType?: MovementType;
  startDate?: string;
  endDate?: string;
}
