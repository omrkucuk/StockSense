import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { useCreateProduct, useUpdateProduct } from "../../hooks/useProducts";
import type { Product } from "../../types/product.types";
import type { Category } from "../../types/category.types";
import type { Supplier } from "../../types/supplier.types";

const productSchema = z.object({
  name: z.string().min(1, "Name is required.").max(200),
  description: z.string().optional(),
  sku: z.string().min(1, "SKU is required."),
  barcode: z.string().optional(),
  unitPrice: z.coerce.number().positive("Price must be greater than 0."),
  criticalStockLevel: z.coerce.number().min(0, "Critical stock level must be 0 or more."),
  categoryId: z.string().min(1, "Category is required."),
  supplierId: z.string().min(1, "Supplier is required."),
  isActive: z.boolean().optional(),
});

type ProductFormData = z.infer<typeof productSchema> & {
  unitPrice: number;
  criticalStockLevel: number;
};

interface ProductFormProps {
  product?: Product;
  categories: Category[];
  suppliers: Supplier[];
  onClose: () => void;
}

const inputClass =
  "w-full bg-gray-800 border border-gray-700 rounded-lg px-3.5 py-2.5 text-sm text-gray-100 placeholder-gray-500 focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500 transition-colors";
const labelClass = "block text-sm font-medium text-gray-300 mb-1.5";
const errorClass = "text-red-400 text-xs mt-1";

const ProductForm = ({ product, categories, suppliers, onClose }: ProductFormProps) => {
  const isEdit = !!product;
  const { mutate: createProduct, isPending: isCreating } = useCreateProduct();
  const { mutate: updateProduct, isPending: isUpdating } = useUpdateProduct();
  const isPending = isCreating || isUpdating;

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<ProductFormData>({
    resolver: zodResolver(productSchema) as any,
    defaultValues: product
      ? {
          name: product.name,
          description: product.description ?? "",
          sku: product.sku,
          barcode: product.barcode ?? "",
          unitPrice: product.unitPrice,
          criticalStockLevel: product.criticalStockLevel,
          categoryId: categories.find((c) => c.name === product.categoryName)?.id ?? "",
          supplierId: suppliers.find((s) => s.name === product.supplierName)?.id ?? "",
          isActive: product.isActive,
        }
      : { isActive: true },
  });

  const onSubmit = (data: ProductFormData) => {
    if (isEdit) {
      updateProduct(
        { id: product.id, data: { ...data, isActive: data.isActive ?? true } },
        {
          onSuccess: (res) => {
            if (res.success) onClose();
          },
        },
      );
    } else {
      createProduct(data, {
        onSuccess: (res) => {
          if (res.success) onClose();
        },
      });
    }
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
      <div className="grid grid-cols-2 gap-4">
        {/* Name */}
        <div className="col-span-2">
          <label className={labelClass}>Name</label>
          <input {...register("name")} placeholder="Product name" className={inputClass} />
          {errors.name && <p className={errorClass}>{errors.name.message}</p>}
        </div>

        {/* SKU */}
        <div>
          <label className={labelClass}>SKU</label>
          <input {...register("sku")} placeholder="ELEC-001" className={inputClass} />
          {errors.sku && <p className={errorClass}>{errors.sku.message}</p>}
        </div>

        {/* Barcode */}
        <div>
          <label className={labelClass}>
            Barcode <span className="text-gray-500">(optional)</span>
          </label>
          <input {...register("barcode")} placeholder="8691234567890" className={inputClass} />
        </div>

        {/* Unit Price */}
        <div>
          <label className={labelClass}>Unit Price</label>
          <input
            {...register("unitPrice")}
            type="number"
            step="0.01"
            placeholder="0.00"
            className={inputClass}
          />
          {errors.unitPrice && <p className={errorClass}>{errors.unitPrice.message}</p>}
        </div>

        {/* Critical Stock Level */}
        <div>
          <label className={labelClass}>Critical Stock Level</label>
          <input
            {...register("criticalStockLevel")}
            type="number"
            placeholder="10"
            className={inputClass}
          />
          {errors.criticalStockLevel && (
            <p className={errorClass}>{errors.criticalStockLevel.message}</p>
          )}
        </div>

        {/* Category */}
        <div>
          <label className={labelClass}>Category</label>
          <select {...register("categoryId")} className={inputClass}>
            <option value="">Select category</option>
            {categories.map((c) => (
              <option key={c.id} value={c.id}>
                {c.name}
              </option>
            ))}
          </select>
          {errors.categoryId && <p className={errorClass}>{errors.categoryId.message}</p>}
        </div>

        {/* Supplier */}
        <div>
          <label className={labelClass}>Supplier</label>
          <select {...register("supplierId")} className={inputClass}>
            <option value="">Select supplier</option>
            {suppliers.map((s) => (
              <option key={s.id} value={s.id}>
                {s.name}
              </option>
            ))}
          </select>
          {errors.supplierId && <p className={errorClass}>{errors.supplierId.message}</p>}
        </div>

        {/* Description */}
        <div className="col-span-2">
          <label className={labelClass}>
            Description <span className="text-gray-500">(optional)</span>
          </label>
          <textarea
            {...register("description")}
            placeholder="Product description"
            rows={3}
            className={inputClass}
          />
        </div>

        {/* isActive — sadece edit modda */}
        {isEdit && (
          <div className="col-span-2 flex items-center gap-2">
            <input
              {...register("isActive")}
              type="checkbox"
              id="isActive"
              className="accent-blue-500 w-4 h-4"
            />
            <label htmlFor="isActive" className="text-sm text-gray-300 cursor-pointer">
              Active
            </label>
          </div>
        )}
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

export default ProductForm;
