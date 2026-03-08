import { useState } from "react";
import { Plus, Trash2, Pencil } from "lucide-react";
import { useCategories, useDeleteCategory } from "../../hooks/useCategories";
import type { Category } from "../../types/category.types";
import Modal from "../../components/common/Modal";
import ConfirmDialog from "../../components/common/ConfirmDialog";
import CategoryForm from "./CategoryForm";

const CategoriesPage = () => {
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const [editCategory, setEditCategory] = useState<Category | null>(null);
  const [deleteId, setDeleteId] = useState<string | null>(null);

  const { data, isLoading } = useCategories();
  const { mutate: deleteCategory, isPending: isDeleting } = useDeleteCategory();

  const categories = data?.data ?? [];

  const handleDelete = () => {
    if (!deleteId) return;
    deleteCategory(deleteId, { onSuccess: () => setDeleteId(null) });
  };

  return (
    <div className="space-y-5">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-semibold text-white">Categories</h1>
          <p className="text-sm text-gray-400 mt-0.5">{categories.length} categories total</p>
        </div>
        <button
          onClick={() => setIsCreateOpen(true)}
          className="flex items-center gap-2 bg-blue-600 hover:bg-blue-500 text-white text-sm font-medium px-4 py-2 rounded-lg transition-colors"
        >
          <Plus size={16} />
          Add Category
        </button>
      </div>

      {/* Table */}
      <div className="bg-gray-900 border border-gray-800 rounded-xl overflow-hidden">
        <table className="w-full">
          <thead>
            <tr className="border-b border-gray-800">
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Name</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Description</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">
                Parent Category
              </th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">
                Sub Categories
              </th>
              <th className="px-4 py-3" />
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr>
                <td colSpan={5} className="text-center py-12">
                  <div className="w-6 h-6 border-2 border-blue-500 border-t-transparent rounded-full animate-spin mx-auto" />
                </td>
              </tr>
            ) : categories.length === 0 ? (
              <tr>
                <td colSpan={5} className="text-center py-12 text-sm text-gray-500">
                  No categories found.
                </td>
              </tr>
            ) : (
              categories.map((category) => (
                <tr
                  key={category.id}
                  className="border-b border-gray-800/50 hover:bg-gray-800/30 transition-colors"
                >
                  <td className="px-4 py-3 text-sm font-medium text-gray-100">{category.name}</td>
                  <td className="px-4 py-3 text-sm text-gray-400">{category.description ?? "—"}</td>
                  <td className="px-4 py-3 text-sm text-gray-400">
                    {category.parentCategoryName ?? "—"}
                  </td>
                  <td className="px-4 py-3 text-sm text-gray-400">
                    {category.subCategories.length > 0
                      ? category.subCategories.map((s) => s.name).join(", ")
                      : "—"}
                  </td>
                  <td className="px-4 py-3">
                    <div className="flex items-center justify-end gap-1">
                      <button
                        onClick={() => setEditCategory(category)}
                        className="p-1.5 text-gray-400 hover:text-blue-400 hover:bg-gray-800 rounded-lg transition-colors"
                      >
                        <Pencil size={14} />
                      </button>
                      <button
                        onClick={() => setDeleteId(category.id)}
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
      </div>

      {/* Create Modal */}
      <Modal
        isOpen={isCreateOpen}
        onClose={() => setIsCreateOpen(false)}
        title="Add Category"
        size="sm"
      >
        <CategoryForm categories={categories} onClose={() => setIsCreateOpen(false)} />
      </Modal>

      {/* Edit Modal */}
      <Modal
        isOpen={!!editCategory}
        onClose={() => setEditCategory(null)}
        title="Edit Category"
        size="sm"
      >
        <CategoryForm
          category={editCategory ?? undefined}
          categories={categories}
          onClose={() => setEditCategory(null)}
        />
      </Modal>

      {/* Delete Confirm */}
      <ConfirmDialog
        isOpen={!!deleteId}
        onClose={() => setDeleteId(null)}
        onConfirm={handleDelete}
        title="Delete Category"
        message="Are you sure you want to delete this category? This action cannot be undone."
        isPending={isDeleting}
      />
    </div>
  );
};

export default CategoriesPage;
