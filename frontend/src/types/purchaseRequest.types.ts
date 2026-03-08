export const PurchaseRequestStatus = {
  Pending: 1,
  Approved: 2,
  Rejected: 3,
  Ordered: 4,
} as const;

export type PurchaseRequestStatus =
  (typeof PurchaseRequestStatus)[keyof typeof PurchaseRequestStatus];

export interface PurchaseRequestItem {
  id: string;
  productId: string;
  productName: string;
  productSKU: string;
  requestedQuantity: number;
  unitPrice: number;
  totalPrice: number;
}

export interface PurchaseRequest {
  id: string;
  supplierId: string;
  supplierName: string;
  status: PurchaseRequestStatus;
  notes?: string;
  requestedBy: string;
  createdAt: string;
  items: PurchaseRequestItem[];
}

export interface CreatePurchaseRequestItem {
  productId: string;
  requestedQuantity: number;
  unitPrice: number;
}

export interface CreatePurchaseRequestRequest {
  supplierId: string;
  notes?: string;
  items: CreatePurchaseRequestItem[];
}
