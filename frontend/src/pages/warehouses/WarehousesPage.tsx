import { useState } from "react";
import { Plus } from "lucide-react";
import { useWarehouses } from "../../hooks/useWarehouses";
import { formatCurrency } from "../../utils/formatCurrency";
import Modal from "../../components/common/Modal";
import Badge from "../../components/common/Badge";
import WarehouseForm from "./WarehouseForm";

const WarehousesPage = () => {
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const { data, isLoading } = useWarehouses();
  const warehouses = data?.data ?? [];

  return (
    <div className="space-y-5">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-semibold text-white">Warehouses</h1>
          <p className="text-sm text-gray-400 mt-0.5">{warehouses.length} warehouses total</p>
        </div>
        <button
          onClick={() => setIsCreateOpen(true)}
          className="flex items-center gap-2 bg-blue-600 hover:bg-blue-500 text-white text-sm font-medium px-4 py-2 rounded-lg transition-colors"
        >
          <Plus size={16} />
          Add Warehouse
        </button>
      </div>

      {/* Table */}
      <div className="bg-gray-900 border border-gray-800 rounded-xl overflow-hidden">
        <table className="w-full">
          <thead>
            <tr className="border-b border-gray-800">
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Name</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Location</th>
              <th className="text-right text-xs font-medium text-gray-400 px-4 py-3">
                Total Products
              </th>
              <th className="text-right text-xs font-medium text-gray-400 px-4 py-3">
                Stock Value
              </th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Status</th>
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr>
                <td colSpan={5} className="text-center py-12">
                  <div className="w-6 h-6 border-2 border-blue-500 border-t-transparent rounded-full animate-spin mx-auto" />
                </td>
              </tr>
            ) : warehouses.length === 0 ? (
              <tr>
                <td colSpan={5} className="text-center py-12 text-sm text-gray-500">
                  No warehouses found.
                </td>
              </tr>
            ) : (
              warehouses.map((warehouse) => (
                <tr
                  key={warehouse.id}
                  className="border-b border-gray-800/50 hover:bg-gray-800/30 transition-colors"
                >
                  <td className="px-4 py-3 text-sm font-medium text-gray-100">{warehouse.name}</td>
                  <td className="px-4 py-3 text-sm text-gray-400">{warehouse.location}</td>
                  <td className="px-4 py-3 text-sm text-gray-400 text-right">
                    {warehouse.totalProducts}
                  </td>
                  <td className="px-4 py-3 text-sm text-gray-200 text-right">
                    {formatCurrency(warehouse.totalStockValue)}
                  </td>
                  <td className="px-4 py-3">
                    <Badge
                      label={warehouse.isActive ? "Active" : "Inactive"}
                      variant={warehouse.isActive ? "green" : "red"}
                    />
                  </td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>

      {/* Create Modal */}
      <Modal
        isOpen={isCreateOpen}
        onClose={() => setIsCreateOpen(false)}
        title="Add Warehouse"
        size="sm"
      >
        <WarehouseForm onClose={() => setIsCreateOpen(false)} />
      </Modal>
    </div>
  );
};

export default WarehousesPage;
