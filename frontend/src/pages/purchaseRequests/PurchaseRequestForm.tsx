import { useState } from "react";
import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { Plus, Trash2 } from "lucide-react";
import { useCreatePurchaseRequest } from "../../hooks/usePurchaseRequests";
import type { Product } from "../../types/product.types";
import type { Supplier } from "../../types/supplier.types";
import type { CreatePurchaseRequestItem } from "../../types/purchaseRequest.types";
import { formatCurrency } from "../../utils/formatCurrency";

const purchaseRequestSchema = z.object({
  supplierId: z.string().min(1, "Supplier is required."),
  notes: z.string().optional(),
});

type PurchaseRequestFormData = z.infer<typeof purchaseRequestSchema>;

interface PurchaseRequestFormProps {
  products: Product[];
  suppliers: Supplier[];
  onClose: () => void;
}

const inputClass =
  "w-full bg-gray-800 border border-gray-700 rounded-lg px-3.5 py-2.5 text-sm text-gray-100 placeholder-gray-500 focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500 transition-colors";
const labelClass = "block text-sm font-medium text-gray-300 mb-1.5";
const errorClass = "text-red-400 text-xs mt-1";

const PurchaseRequestForm = ({ products, suppliers, onClose }: PurchaseRequestFormProps) => {
  const { mutate: createRequest, isPending } = useCreatePurchaseRequest();
  const [items, setItems] = useState<CreatePurchaseRequestItem[]>([]);
  const [selectedProductId, setSelectedProductId] = useState("");
  const [quantity, setQuantity] = useState("");
  const [unitPrice, setUnitPrice] = useState("");
  const [itemError, setItemError] = useState("");

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<PurchaseRequestFormData>({
    resolver: zodResolver(purchaseRequestSchema),
  });

  const handleAddItem = () => {
    if (!selectedProductId) return setItemError("Please select a product.");
    if (!quantity || Number(quantity) <= 0) return setItemError("Quantity must be greater than 0.");
    if (!unitPrice || Number(unitPrice) <= 0)
      return setItemError("Unit price must be greater than 0.");
    if (items.find((i) => i.productId === selectedProductId))
      return setItemError("This product is already added.");

    setItems([
      ...items,
      {
        productId: selectedProductId,
        requestedQuantity: Number(quantity),
        unitPrice: Number(unitPrice),
      },
    ]);

    setSelectedProductId("");
    setQuantity("");
    setUnitPrice("");
    setItemError("");
  };

  const handleRemoveItem = (productId: string) => {
    setItems(items.filter((i) => i.productId !== productId));
  };

  const onSubmit = (data: PurchaseRequestFormData) => {
    if (items.length === 0) return setItemError("At least one item is required.");
    createRequest(
      { ...data, items },
      {
        onSuccess: (res) => {
          if (res.success) onClose();
        },
      },
    );
  };

  const getProductName = (id: string) => products.find((p) => p.id === id)?.name ?? "";

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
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

      {/* Notes */}
      <div>
        <label className={labelClass}>
          Notes <span className="text-gray-500">(optional)</span>
        </label>
        <textarea
          {...register("notes")}
          placeholder="Additional notes"
          rows={2}
          className={inputClass}
        />
      </div>

      {/* Add Item */}
      <div className="border border-gray-800 rounded-lg p-4 space-y-3">
        <p className="text-sm font-medium text-gray-300">Items</p>
        <div className="grid grid-cols-3 gap-2">
          <select
            value={selectedProductId}
            onChange={(e) => setSelectedProductId(e.target.value)}
            className={inputClass}
          >
            <option value="">Select product</option>
            {products.map((p) => (
              <option key={p.id} value={p.id}>
                {p.name}
              </option>
            ))}
          </select>
          <input
            type="number"
            value={quantity}
            onChange={(e) => setQuantity(e.target.value)}
            placeholder="Quantity"
            className={inputClass}
          />
          <input
            type="number"
            value={unitPrice}
            onChange={(e) => setUnitPrice(e.target.value)}
            placeholder="Unit Price"
            className={inputClass}
          />
        </div>
        {itemError && <p className={errorClass}>{itemError}</p>}
        <button
          type="button"
          onClick={handleAddItem}
          className="flex items-center gap-2 text-sm text-blue-400 hover:text-blue-300 transition-colors"
        >
          <Plus size={14} />
          Add Item
        </button>

        {/* Items List */}
        {items.length > 0 && (
          <div className="space-y-2 mt-2">
            {items.map((item) => (
              <div
                key={item.productId}
                className="flex items-center justify-between bg-gray-800 rounded-lg px-3 py-2"
              >
                <div className="flex items-center gap-4">
                  <span className="text-sm text-gray-100">{getProductName(item.productId)}</span>
                  <span className="text-xs text-gray-400">Qty: {item.requestedQuantity}</span>
                  <span className="text-xs text-gray-400">{formatCurrency(item.unitPrice)}</span>
                  <span className="text-xs text-emerald-400">
                    Total: {formatCurrency(item.requestedQuantity * item.unitPrice)}
                  </span>
                </div>
                <button
                  type="button"
                  onClick={() => handleRemoveItem(item.productId)}
                  className="text-gray-500 hover:text-red-400 transition-colors"
                >
                  <Trash2 size={14} />
                </button>
              </div>
            ))}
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
          {isPending ? "Saving..." : "Create"}
        </button>
      </div>
    </form>
  );
};

export default PurchaseRequestForm;
