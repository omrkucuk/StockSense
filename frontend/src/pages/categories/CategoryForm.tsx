import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { useCreateCategory, useUpdateCategory } from "../../hooks/useCategories";
import type { Category } from "../../types/category.types";

const categorySchema = z.object({
  name: z.string().min(1, "Name is required.").max(100),
  description: z.string().optional(),
  parentCategoryId: z.string().optional(),
});

type CategoryFormData = z.infer<typeof categorySchema>;

interface CategoryFormProps {
  category?: Category;
  categories: Category[];
  onClose: () => void;
}

const inputClass =
  "w-full bg-gray-800 border border-gray-700 rounded-lg px-3.5 py-2.5 text-sm text-gray-100 placeholder-gray-500 focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500 transition-colors";
const labelClass = "block text-sm font-medium text-gray-300 mb-1.5";
const errorClass = "text-red-400 text-xs mt-1";

const CategoryForm = ({ category, categories, onClose }: CategoryFormProps) => {
  const isEdit = !!category;
  const { mutate: createCategory, isPending: isCreating } = useCreateCategory();
  const { mutate: updateCategory, isPending: isUpdating } = useUpdateCategory();
  const isPending = isCreating || isUpdating;

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<CategoryFormData>({
    resolver: zodResolver(categorySchema),
    defaultValues: category
      ? {
          name: category.name,
          description: category.description ?? "",
          parentCategoryId: category.parentCategoryId ?? "",
        }
      : {},
  });

  const onSubmit = (data: CategoryFormData) => {
    const payload = {
      ...data,
      parentCategoryId: data.parentCategoryId || undefined,
    };

    if (isEdit) {
      updateCategory(
        { id: category.id, data: payload },
        {
          onSuccess: (res) => {
            if (res.success) onClose();
          },
        },
      );
    } else {
      createCategory(payload, {
        onSuccess: (res) => {
          if (res.success) onClose();
        },
      });
    }
  };

  // Edit modda kendi kendisini parent olarak seçemesin
  const filteredCategories = categories.filter((c) => c.id !== category?.id);

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
      {/* Name */}
      <div>
        <label className={labelClass}>Name</label>
        <input {...register("name")} placeholder="Category name" className={inputClass} />
        {errors.name && <p className={errorClass}>{errors.name.message}</p>}
      </div>

      {/* Description */}
      <div>
        <label className={labelClass}>
          Description <span className="text-gray-500">(optional)</span>
        </label>
        <textarea
          {...register("description")}
          placeholder="Category description"
          rows={3}
          className={inputClass}
        />
      </div>

      {/* Parent Category */}
      <div>
        <label className={labelClass}>
          Parent Category <span className="text-gray-500">(optional)</span>
        </label>
        <select {...register("parentCategoryId")} className={inputClass}>
          <option value="">None</option>
          {filteredCategories.map((c) => (
            <option key={c.id} value={c.id}>
              {c.name}
            </option>
          ))}
        </select>
      </div>

      {/* Actions */}
      <div className="flex items-center justify-end gap-3 pt-2">
        <button
          type="button"
          onClick={onClose}
          className="px-4 py-2 text-sm text-gray-400 hover:text-gray-100 hover:bg-gray-800 rounded-lg transition-colors"
        >
          Cancel
        </button>
        <button
          type="submit"
          disabled={isPending}
          className="px-4 py-2 text-sm bg-blue-600 hover:bg-blue-500 disabled:bg-blue-800 disabled:cursor-not-allowed text-white font-medium rounded-lg transition-colors"
        >
          {isPending ? "Saving..." : isEdit ? "Update" : "Create"}
        </button>
      </div>
    </form>
  );
};

export default CategoryForm;
