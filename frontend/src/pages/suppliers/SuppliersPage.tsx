import { useState } from "react";
import { Plus, Search, Trash2, Pencil } from "lucide-react";
import { useSuppliers, useDeleteSupplier } from "../../hooks/useSuppliers";
import type { Supplier } from "../../types/supplier.types";
import Modal from "../../components/common/Modal";
import ConfirmDialog from "../../components/common/ConfirmDialog";
import Pagination from "../../components/common/Pagination";
import Badge from "../../components/common/Badge";
import SupplierForm from "./SupplierForm";

const SuppliersPage = () => {
  const [search, setSearch] = useState("");
  const [params, setParams] = useState({ pageNumber: 1, pageSize: 10 });
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const [editSupplier, setEditSupplier] = useState<Supplier | null>(null);
  const [deleteId, setDeleteId] = useState<string | null>(null);

  const { data, isLoading } = useSuppliers({ ...params, search });
  const { mutate: deleteSupplier, isPending: isDeleting } = useDeleteSupplier();

  const suppliers = data?.data?.items ?? [];
  const pagination = data?.data;

  const handleDelete = () => {
    if (!deleteId) return;
    deleteSupplier(deleteId, { onSuccess: () => setDeleteId(null) });
  };

  return (
    <div className="space-y-5">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-semibold text-white">Suppliers</h1>
          <p className="text-sm text-gray-400 mt-0.5">
            {pagination?.totalCount ?? 0} suppliers total
          </p>
        </div>
        <button
          onClick={() => setIsCreateOpen(true)}
          className="flex items-center gap-2 bg-blue-600 hover:bg-blue-500 text-white text-sm font-medium px-4 py-2 rounded-lg transition-colors"
        >
          <Plus size={16} />
          Add Supplier
        </button>
      </div>

      {/* Search */}
      <div className="bg-gray-900 border border-gray-800 rounded-xl p-4">
        <div className="relative max-w-sm">
          <Search size={15} className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-500" />
          <input
            value={search}
            onChange={(e) => {
              setSearch(e.target.value);
              setParams((prev) => ({ ...prev, pageNumber: 1 }));
            }}
            placeholder="Search suppliers..."
            className="w-full bg-gray-800 border border-gray-700 rounded-lg pl-9 pr-3 py-2 text-sm text-gray-100 placeholder-gray-500 focus:outline-none focus:border-blue-500 transition-colors"
          />
        </div>
      </div>

      {/* Table */}
      <div className="bg-gray-900 border border-gray-800 rounded-xl overflow-hidden">
        <table className="w-full">
          <thead>
            <tr className="border-b border-gray-800">
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Name</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">
                Contact Person
              </th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Email</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Phone</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Address</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Products</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Status</th>
              <th className="px-4 py-3" />
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr>
                <td colSpan={8} className="text-center py-12">
                  <div className="w-6 h-6 border-2 border-blue-500 border-t-transparent rounded-full animate-spin mx-auto" />
                </td>
              </tr>
            ) : suppliers.length === 0 ? (
              <tr>
                <td colSpan={8} className="text-center py-12 text-sm text-gray-500">
                  No suppliers found.
                </td>
              </tr>
            ) : (
              suppliers.map((supplier) => (
                <tr
                  key={supplier.id}
                  className="border-b border-gray-800/50 hover:bg-gray-800/30 transition-colors"
                >
                  <td className="px-4 py-3 text-sm font-medium text-gray-100">{supplier.name}</td>
                  <td className="px-4 py-3 text-sm text-gray-400">{supplier.contactPerson}</td>
                  <td className="px-4 py-3 text-sm text-gray-400">{supplier.email}</td>
                  <td className="px-4 py-3 text-sm text-gray-400">{supplier.phone}</td>
                  <td className="px-4 py-3 text-sm text-gray-400">{supplier.address}</td>
                  <td className="px-4 py-3 text-sm text-gray-400">{supplier.productCount}</td>
                  <td className="px-4 py-3">
                    <Badge
                      label={supplier.isActive ? "Active" : "Inactive"}
                      variant={supplier.isActive ? "green" : "red"}
                    />
                  </td>
                  <td className="px-4 py-3">
                    <div className="flex items-center justify-end gap-1">
                      <button
                        onClick={() => setEditSupplier(supplier)}
                        className="p-1.5 text-gray-400 hover:text-blue-400 hover:bg-gray-800 rounded-lg transition-colors"
                      >
                        <Pencil size={14} />
                      </button>
                      <button
                        onClick={() => setDeleteId(supplier.id)}
                        className="p-1.5 text-gray-400 hover:text-red-400 hover:bg-gray-800 rounded-lg transition-colors"
                      >
                        <Trash2 size={14} />
                      </button>
                    </div>
                  </td>
                </tr>
              ))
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
        title="Add Supplier"
        size="md"
      >
        <SupplierForm onClose={() => setIsCreateOpen(false)} />
      </Modal>

      {/* Edit Modal */}
      <Modal
        isOpen={!!editSupplier}
        onClose={() => setEditSupplier(null)}
        title="Edit Supplier"
        size="md"
      >
        <SupplierForm supplier={editSupplier ?? undefined} onClose={() => setEditSupplier(null)} />
      </Modal>

      {/* Delete Confirm */}
      <ConfirmDialog
        isOpen={!!deleteId}
        onClose={() => setDeleteId(null)}
        onConfirm={handleDelete}
        title="Delete Supplier"
        message="Are you sure you want to delete this supplier? This action cannot be undone."
        isPending={isDeleting}
      />
    </div>
  );
};

export default SuppliersPage;
