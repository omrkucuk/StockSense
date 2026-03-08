import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { useCreateWarehouse } from "../../hooks/useWarehouses";

const warehouseSchema = z.object({
  name: z.string().min(1, "Name is required."),
  location: z.string().min(1, "Location is required."),
  description: z.string().optional(),
});

type WarehouseFormData = z.infer<typeof warehouseSchema>;

interface WarehouseFormProps {
  onClose: () => void;
}

const inputClass =
  "w-full bg-gray-800 border border-gray-700 rounded-lg px-3.5 py-2.5 text-sm text-gray-100 placeholder-gray-500 focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500 transition-colors";
const labelClass = "block text-sm font-medium text-gray-300 mb-1.5";
const errorClass = "text-red-400 text-xs mt-1";

const WarehouseForm = ({ onClose }: WarehouseFormProps) => {
  const { mutate: createWarehouse, isPending } = useCreateWarehouse();

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<WarehouseFormData>({
    resolver: zodResolver(warehouseSchema),
  });

  const onSubmit = (data: WarehouseFormData) => {
    createWarehouse(data, {
      onSuccess: (res) => {
        if (res.success) onClose();
      },
    });
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
      <div>
        <label className={labelClass}>Name</label>
        <input {...register("name")} placeholder="Warehouse name" className={inputClass} />
        {errors.name && <p className={errorClass}>{errors.name.message}</p>}
      </div>

      <div>
        <label className={labelClass}>Location</label>
        <input {...register("location")} placeholder="İstanbul, Türkiye" className={inputClass} />
        {errors.location && <p className={errorClass}>{errors.location.message}</p>}
      </div>

      <div>
        <label className={labelClass}>
          Description <span className="text-gray-500">(optional)</span>
        </label>
        <textarea
          {...register("description")}
          placeholder="Warehouse description"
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

export default WarehouseForm;
