import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { useCreateStockMovement } from "../../hooks/useStockMovements";
import { MovementType } from "../../types/stockMovement.types";
import type { Product } from "../../types/product.types";
import type { Warehouse } from "../../types/warehouse.types";

const stockMovementSchema = z.object({
  productId: z.string().min(1, "Product is required."),
  warehouseId: z.string().min(1, "Warehouse is required."),
  movementType: z.coerce.number().min(1, "Movement type is required."),
  quantity: z.coerce.number().positive("Quantity must be greater than 0."),
  unitPrice: z.coerce.number().positive("Unit price must be greater than 0."),
  referenceNo: z.string().optional(),
  note: z.string().optional(),
});

type StockMovementFormData = z.infer<typeof stockMovementSchema>;

interface StockMovementFormProps {
  products: Product[];
  warehouses: Warehouse[];
  onClose: () => void;
}

const inputClass =
  "w-full bg-gray-800 border border-gray-700 rounded-lg px-3.5 py-2.5 text-sm text-gray-100 placeholder-gray-500 focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500 transition-colors";
const labelClass = "block text-sm font-medium text-gray-300 mb-1.5";
const errorClass = "text-red-400 text-xs mt-1";

const StockMovementForm = ({ products, warehouses, onClose }: StockMovementFormProps) => {
  const { mutate: createMovement, isPending } = useCreateStockMovement();

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<StockMovementFormData>({
    resolver: zodResolver(stockMovementSchema) as any,
  });

  const onSubmit = (data: StockMovementFormData) => {
    createMovement(
      { ...data, movementType: data.movementType as any },
      {
        onSuccess: (res) => {
          if (res.success) onClose();
        },
      },
    );
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
      {/* Product */}
      <div>
        <label className={labelClass}>Product</label>
        <select {...register("productId")} className={inputClass}>
          <option value="">Select product</option>
          {products.map((p) => (
            <option key={p.id} value={p.id}>
              {p.name} (Stock: {p.totalStock})
            </option>
          ))}
        </select>
        {errors.productId && <p className={errorClass}>{errors.productId.message}</p>}
      </div>

      {/* Warehouse */}
      <div>
        <label className={labelClass}>Warehouse</label>
        <select {...register("warehouseId")} className={inputClass}>
          <option value="">Select warehouse</option>
          {warehouses.map((w) => (
            <option key={w.id} value={w.id}>
              {w.name}
            </option>
          ))}
        </select>
        {errors.warehouseId && <p className={errorClass}>{errors.warehouseId.message}</p>}
      </div>

      {/* Movement Type */}
      <div>
        <label className={labelClass}>Movement Type</label>
        <select {...register("movementType")} className={inputClass}>
          <option value="">Select type</option>
          <option value={MovementType.StockIn}>Stock In</option>
          <option value={MovementType.StockOut}>Stock Out</option>
          <option value={MovementType.Transfer}>Transfer</option>
          <option value={MovementType.Adjustment}>Adjustment</option>
        </select>
        {errors.movementType && <p className={errorClass}>{errors.movementType.message}</p>}
      </div>

      <div className="grid grid-cols-2 gap-4">
        {/* Quantity */}
        <div>
          <label className={labelClass}>Quantity</label>
          <input {...register("quantity")} type="number" placeholder="0" className={inputClass} />
          {errors.quantity && <p className={errorClass}>{errors.quantity.message}</p>}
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
      </div>

      {/* Reference No */}
      <div>
        <label className={labelClass}>
          Reference No <span className="text-gray-500">(optional)</span>
        </label>
        <input {...register("referenceNo")} placeholder="STK-006" className={inputClass} />
      </div>

      {/* Note */}
      <div>
        <label className={labelClass}>
          Note <span className="text-gray-500">(optional)</span>
        </label>
        <textarea
          {...register("note")}
          placeholder="Additional notes"
          rows={2}
          className={inputClass}
        />
      </div>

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
          {isPending ? "Saving..." : "Create"}
        </button>
      </div>
    </form>
  );
};

export default StockMovementForm;
