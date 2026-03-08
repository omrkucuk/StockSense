import { useState } from "react";
import { Plus, Search, Filter, Trash2, Pencil } from "lucide-react";
import { useProducts, useDeleteProduct } from "../../hooks/useProducts";
import { useCategories } from "../../hooks/useCategories";
import { useSuppliers } from "../../hooks/useSuppliers";
import type { ProductParams, Product } from "../../types/product.types";
import { formatCurrency } from "../../utils/formatCurrency";
import { formatDate } from "../../utils/formatDate";
import Modal from "../../components/common/Modal";
import ConfirmDialog from "../../components/common/ConfirmDialog";
import Pagination from "../../components/common/Pagination";
import Badge from "../../components/common/Badge";
import ProductForm from "./ProductForm";

const ProductsPage = () => {
  const [params, setParams] = useState<ProductParams>({
    pageNumber: 1,
    pageSize: 10,
  });
  const [search, setSearch] = useState("");
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const [editProduct, setEditProduct] = useState<Product | null>(null);
  const [deleteId, setDeleteId] = useState<string | null>(null);

  const { data, isLoading } = useProducts(params);
  const { data: categoriesRes } = useCategories();
  const { data: suppliersRes } = useSuppliers();
  const { mutate: deleteProduct, isPending: isDeleting } = useDeleteProduct();

  const products = data?.data?.items ?? [];
  const pagination = data?.data;
  const categories = categoriesRes?.data ?? [];
  const suppliers = suppliersRes?.data?.items ?? [];

  const handleSearch = (e: React.FormEvent) => {
    e.preventDefault();
    setParams((prev) => ({ ...prev, search, pageNumber: 1 }));
  };

  const handleDelete = () => {
    if (!deleteId) return;
    deleteProduct(deleteId, { onSuccess: () => setDeleteId(null) });
  };

  return (
    <div className="space-y-5">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-semibold text-white">Products</h1>
          <p className="text-sm text-gray-400 mt-0.5">
            {pagination?.totalCount ?? 0} products total
          </p>
        </div>
        <button
          onClick={() => setIsCreateOpen(true)}
          className="flex items-center gap-2 bg-blue-600 hover:bg-blue-500 text-white text-sm font-medium px-4 py-2 rounded-lg transition-colors"
        >
          <Plus size={16} />
          Add Product
        </button>
      </div>

      {/* Filters */}
      <div className="bg-gray-900 border border-gray-800 rounded-xl p-4">
        <div className="flex flex-wrap gap-3">
          {/* Search */}
          <form onSubmit={handleSearch} className="flex gap-2 flex-1 min-w-48">
            <div className="relative flex-1">
              <Search
                size={15}
                className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-500"
              />
              <input
                value={search}
                onChange={(e) => setSearch(e.target.value)}
                placeholder="Search by name, SKU, barcode..."
                className="w-full bg-gray-800 border border-gray-700 rounded-lg pl-9 pr-3 py-2 text-sm text-gray-100 placeholder-gray-500 focus:outline-none focus:border-blue-500 transition-colors"
              />
            </div>
            <button
              type="submit"
              className="px-3 py-2 bg-gray-800 border border-gray-700 rounded-lg text-gray-400 hover:text-gray-100 hover:border-gray-600 transition-colors"
            >
              <Filter size={15} />
            </button>
          </form>

          {/* Category Filter */}
          <select
            onChange={(e) =>
              setParams((prev) => ({
                ...prev,
                categoryId: e.target.value || undefined,
                pageNumber: 1,
              }))
            }
            className="bg-gray-800 border border-gray-700 rounded-lg px-3 py-2 text-sm text-gray-300 focus:outline-none focus:border-blue-500 transition-colors"
          >
            <option value="">All Categories</option>
            {categories.map((c) => (
              <option key={c.id} value={c.id}>
                {c.name}
              </option>
            ))}
          </select>

          {/* Supplier Filter */}
          <select
            onChange={(e) =>
              setParams((prev) => ({
                ...prev,
                supplierId: e.target.value || undefined,
                pageNumber: 1,
              }))
            }
            className="bg-gray-800 border border-gray-700 rounded-lg px-3 py-2 text-sm text-gray-300 focus:outline-none focus:border-blue-500 transition-colors"
          >
            <option value="">All Suppliers</option>
            {suppliers.map((s) => (
              <option key={s.id} value={s.id}>
                {s.name}
              </option>
            ))}
          </select>

          {/* Low Stock Filter */}
          <label className="flex items-center gap-2 px-3 py-2 bg-gray-800 border border-gray-700 rounded-lg cursor-pointer">
            <input
              type="checkbox"
              onChange={(e) =>
                setParams((prev) => ({
                  ...prev,
                  onlyLowStock: e.target.checked || undefined,
                  pageNumber: 1,
                }))
              }
              className="accent-blue-500"
            />
            <span className="text-sm text-gray-300">Low Stock</span>
          </label>
        </div>
      </div>

      {/* Table */}
      <div className="bg-gray-900 border border-gray-800 rounded-xl overflow-hidden">
        <table className="w-full">
          <thead>
            <tr className="border-b border-gray-800">
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Product</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">SKU</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Category</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Supplier</th>
              <th className="text-right text-xs font-medium text-gray-400 px-4 py-3">Price</th>
              <th className="text-right text-xs font-medium text-gray-400 px-4 py-3">Stock</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Status</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Created</th>
              <th className="px-4 py-3" />
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr>
                <td colSpan={9} className="text-center py-12">
                  <div className="w-6 h-6 border-2 border-blue-500 border-t-transparent rounded-full animate-spin mx-auto" />
                </td>
              </tr>
            ) : products.length === 0 ? (
              <tr>
                <td colSpan={9} className="text-center py-12 text-sm text-gray-500">
                  No products found.
                </td>
              </tr>
            ) : (
              products.map((product) => (
                <tr
                  key={product.id}
                  className="border-b border-gray-800/50 hover:bg-gray-800/30 transition-colors"
                >
                  <td className="px-4 py-3">
                    <p className="text-sm font-medium text-gray-100">{product.name}</p>
                    {product.barcode && <p className="text-xs text-gray-500">{product.barcode}</p>}
                  </td>
                  <td className="px-4 py-3 text-sm text-gray-400">{product.sku}</td>
                  <td className="px-4 py-3 text-sm text-gray-400">{product.categoryName}</td>
                  <td className="px-4 py-3 text-sm text-gray-400">{product.supplierName}</td>
                  <td className="px-4 py-3 text-sm text-gray-200 text-right">
                    {formatCurrency(product.unitPrice)}
                  </td>
                  <td className="px-4 py-3 text-right">
                    <span
                      className={`text-sm font-medium ${
                        product.totalStock <= product.criticalStockLevel
                          ? "text-red-400"
                          : "text-emerald-400"
                      }`}
                    >
                      {product.totalStock}
                    </span>
                  </td>
                  <td className="px-4 py-3">
                    <Badge
                      label={product.isActive ? "Active" : "Inactive"}
                      variant={product.isActive ? "green" : "red"}
                    />
                  </td>
                  <td className="px-4 py-3 text-sm text-gray-500">
                    {formatDate(product.createdAt)}
                  </td>
                  <td className="px-4 py-3">
                    <div className="flex items-center justify-end gap-1">
                      <button
                        onClick={() => setEditProduct(product)}
                        className="p-1.5 text-gray-400 hover:text-blue-400 hover:bg-gray-800 rounded-lg transition-colors"
                      >
                        <Pencil size={14} />
                      </button>
                      <button
                        onClick={() => setDeleteId(product.id)}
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

        {/* Pagination */}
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
        title="Add Product"
        size="lg"
      >
        <ProductForm
          categories={categories}
          suppliers={suppliers}
          onClose={() => setIsCreateOpen(false)}
        />
      </Modal>

      {/* Edit Modal */}
      <Modal
        isOpen={!!editProduct}
        onClose={() => setEditProduct(null)}
        title="Edit Product"
        size="lg"
      >
        <ProductForm
          product={editProduct ?? undefined}
          categories={categories}
          suppliers={suppliers}
          onClose={() => setEditProduct(null)}
        />
      </Modal>

      {/* Delete Confirm */}
      <ConfirmDialog
        isOpen={!!deleteId}
        onClose={() => setDeleteId(null)}
        onConfirm={handleDelete}
        title="Delete Product"
        message="Are you sure you want to delete this product? This action cannot be undone."
        isPending={isDeleting}
      />
    </div>
  );
};

export default ProductsPage;
