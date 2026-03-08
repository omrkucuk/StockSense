export interface Product {
  id: string;
  name: string;
  sku: string;
  barcode?: string;
  description?: string;
  unitPrice: number;
  criticalStockLevel: number;
  isActive: boolean;
  categoryName: string;
  supplierName: string;
  totalStock: number;
  createdAt: string;
}

export interface CreateProductRequest {
  name: string;
  description?: string;
  sku: string;
  barcode?: string;
  unitPrice: number;
  criticalStockLevel: number;
  categoryId: string;
  supplierId: string;
}

export interface UpdateProductRequest extends CreateProductRequest {
  isActive: boolean;
}

export interface ProductParams {
  pageNumber?: number;
  pageSize?: number;
  search?: string;
  categoryId?: string;
  supplierId?: string;
  isActive?: boolean;
  onlyLowStock?: boolean;
}
