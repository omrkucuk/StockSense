import { useState } from "react";
import { Plus } from "lucide-react";
import { useStockMovements } from "../../hooks/useStockMovements";
import { useProducts } from "../../hooks/useProducts";
import { useWarehouses } from "../../hooks/useWarehouses";
import { type StockMovementParams, MovementType } from "../../types/stockMovement.types";
import { formatCurrency } from "../../utils/formatCurrency";
import { formatDate } from "../../utils/formatDate";
import Modal from "../../components/common/Modal";
import Pagination from "../../components/common/Pagination";
import Badge from "../../components/common/Badge";
import StockMovementForm from "./StockMovementForm";

const movementTypeLabel = (type: number) => {
  switch (type) {
    case MovementType.StockIn:
      return { label: "Stock In", variant: "green" as const };
    case MovementType.StockOut:
      return { label: "Stock Out", variant: "red" as const };
    case MovementType.Transfer:
      return { label: "Transfer", variant: "blue" as const };
    case MovementType.Adjustment:
      return { label: "Adjustment", variant: "yellow" as const };
    default:
      return { label: "Unknown", variant: "gray" as const };
  }
};

const StockMovementsPage = () => {
  const [params, setParams] = useState<StockMovementParams>({ pageNumber: 1, pageSize: 10 });
  const [isCreateOpen, setIsCreateOpen] = useState(false);

  const { data, isLoading } = useStockMovements(params);
  const { data: productsRes } = useProducts({ pageSize: 100 });
  const { data: warehousesRes } = useWarehouses();

  const movements = data?.data?.items ?? [];
  const pagination = data?.data;
  const products = productsRes?.data?.items ?? [];
  const warehouses = warehousesRes?.data ?? [];

  return (
    <div className="space-y-5">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-semibold text-white">Stock Movements</h1>
          <p className="text-sm text-gray-400 mt-0.5">
            {pagination?.totalCount ?? 0} movements total
          </p>
        </div>
        <button
          onClick={() => setIsCreateOpen(true)}
          className="flex items-center gap-2 bg-blue-600 hover:bg-blue-500 text-white text-sm font-medium px-4 py-2 rounded-lg transition-colors"
        >
          <Plus size={16} />
          Add Movement
        </button>
      </div>

      {/* Filters */}
      <div className="bg-gray-900 border border-gray-800 rounded-xl p-4">
        <div className="flex flex-wrap gap-3">
          {/* Product Filter */}
          <select
            onChange={(e) =>
              setParams((prev) => ({
                ...prev,
                productId: e.target.value || undefined,
                pageNumber: 1,
              }))
            }
            className="bg-gray-800 border border-gray-700 rounded-lg px-3 py-2 text-sm text-gray-300 focus:outline-none focus:border-blue-500 transition-colors"
          >
            <option value="">All Products</option>
            {products.map((p) => (
              <option key={p.id} value={p.id}>
                {p.name}
              </option>
            ))}
          </select>

          {/* Warehouse Filter */}
          <select
            onChange={(e) =>
              setParams((prev) => ({
                ...prev,
                warehouseId: e.target.value || undefined,
                pageNumber: 1,
              }))
            }
            className="bg-gray-800 border border-gray-700 rounded-lg px-3 py-2 text-sm text-gray-300 focus:outline-none focus:border-blue-500 transition-colors"
          >
            <option value="">All Warehouses</option>
            {warehouses.map((w) => (
              <option key={w.id} value={w.id}>
                {w.name}
              </option>
            ))}
          </select>

          {/* Movement Type Filter */}
          <select
            onChange={(e) =>
              setParams((prev) => ({
                ...prev,
                movementType: e.target.value ? (Number(e.target.value) as MovementType) : undefined,
                pageNumber: 1,
              }))
            }
            className="bg-gray-800 border border-gray-700 rounded-lg px-3 py-2 text-sm text-gray-300 focus:outline-none focus:border-blue-500 transition-colors"
          >
            <option value="">All Types</option>
            <option value={MovementType.StockIn}>Stock In</option>
            <option value={MovementType.StockOut}>Stock Out</option>
            <option value={MovementType.Transfer}>Transfer</option>
            <option value={MovementType.Adjustment}>Adjustment</option>
          </select>

          {/* Date Filters */}
          <input
            type="date"
            onChange={(e) =>
              setParams((prev) => ({
                ...prev,
                startDate: e.target.value || undefined,
                pageNumber: 1,
              }))
            }
            className="bg-gray-800 border border-gray-700 rounded-lg px-3 py-2 text-sm text-gray-300 focus:outline-none focus:border-blue-500 transition-colors"
          />
          <input
            type="date"
            onChange={(e) =>
              setParams((prev) => ({
                ...prev,
                endDate: e.target.value || undefined,
                pageNumber: 1,
              }))
            }
            className="bg-gray-800 border border-gray-700 rounded-lg px-3 py-2 text-sm text-gray-300 focus:outline-none focus:border-blue-500 transition-colors"
          />
        </div>
      </div>

      {/* Table */}
      <div className="bg-gray-900 border border-gray-800 rounded-xl overflow-hidden">
        <table className="w-full">
          <thead>
            <tr className="border-b border-gray-800">
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Product</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Warehouse</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Type</th>
              <th className="text-right text-xs font-medium text-gray-400 px-4 py-3">Quantity</th>
              <th className="text-right text-xs font-medium text-gray-400 px-4 py-3">Unit Price</th>
              <th className="text-right text-xs font-medium text-gray-400 px-4 py-3">Total</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Reference</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Created By</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Date</th>
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr>
                <td colSpan={9} className="text-center py-12">
                  <div className="w-6 h-6 border-2 border-blue-500 border-t-transparent rounded-full animate-spin mx-auto" />
                </td>
              </tr>
            ) : movements.length === 0 ? (
              <tr>
                <td colSpan={9} className="text-center py-12 text-sm text-gray-500">
                  No movements found.
                </td>
              </tr>
            ) : (
              movements.map((movement) => {
                const { label, variant } = movementTypeLabel(movement.movementType);
                return (
                  <tr
                    key={movement.id}
                    className="border-b border-gray-800/50 hover:bg-gray-800/30 transition-colors"
                  >
                    <td className="px-4 py-3 text-sm font-medium text-gray-100">
                      {movement.productName}
                    </td>
                    <td className="px-4 py-3 text-sm text-gray-400">{movement.warehouseName}</td>
                    <td className="px-4 py-3">
                      <Badge label={label} variant={variant} />
                    </td>
                    <td className="px-4 py-3 text-sm text-gray-200 text-right">
                      {movement.quantity}
                    </td>
                    <td className="px-4 py-3 text-sm text-gray-400 text-right">
                      {formatCurrency(movement.unitPrice)}
                    </td>
                    <td className="px-4 py-3 text-sm text-gray-200 text-right">
                      {formatCurrency(movement.totalPrice)}
                    </td>
                    <td className="px-4 py-3 text-sm text-gray-400">
                      {movement.referenceNo ?? "—"}
                    </td>
                    <td className="px-4 py-3 text-sm text-gray-400">{movement.createdBy}</td>
                    <td className="px-4 py-3 text-sm text-gray-500">
                      {formatDate(movement.createdAt)}
                    </td>
                  </tr>
                );
              })
            )}
          </tbody>
        </table>

        {pagination && pagination.totalPages > 1 && (
          <div className="px-4 py-3 border-t border-gray-800">
            <Pagination
              pageNumber={pagination.pageNumber}
              totalPages={pagination.totalPages}
              hasPreviousPage={pagination.hasPreviousPage}
              hasNextPage={pagination.hasNextPage}
              onPageChange={(page) => setParams((prev) => ({ ...prev, pageNumber: page }))}
            />
          </div>
        )}
      </div>

      {/* Create Modal */}
      <Modal
        isOpen={isCreateOpen}
        onClose={() => setIsCreateOpen(false)}
        title="Add Stock Movement"
        size="md"
      >
        <StockMovementForm
          products={products}
          warehouses={warehouses}
          onClose={() => setIsCreateOpen(false)}
        />
      </Modal>
    </div>
  );
};

export default StockMovementsPage;
