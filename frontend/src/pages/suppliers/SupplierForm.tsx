import { useForm } from "react-hook-form";
import { zodResolver } from "@hookform/resolvers/zod";
import { z } from "zod";
import { useCreateSupplier, useUpdateSupplier } from "../../hooks/useSuppliers";
import type { Supplier } from "../../types/supplier.types";

const supplierSchema = z.object({
  name: z.string().min(1, "Name is required."),
  contactPerson: z.string().min(1, "Contact person is required."),
  email: z.string().email("Invalid email format."),
  phone: z.string().min(1, "Phone is required."),
  address: z.string().min(1, "Address is required."),
  isActive: z.boolean().optional(),
});

type SupplierFormData = z.infer<typeof supplierSchema>;

interface SupplierFormProps {
  supplier?: Supplier;
  onClose: () => void;
}

const inputClass =
  "w-full bg-gray-800 border border-gray-700 rounded-lg px-3.5 py-2.5 text-sm text-gray-100 placeholder-gray-500 focus:outline-none focus:border-blue-500 focus:ring-1 focus:ring-blue-500 transition-colors";
const labelClass = "block text-sm font-medium text-gray-300 mb-1.5";
const errorClass = "text-red-400 text-xs mt-1";

const SupplierForm = ({ supplier, onClose }: SupplierFormProps) => {
  const isEdit = !!supplier;
  const { mutate: createSupplier, isPending: isCreating } = useCreateSupplier();
  const { mutate: updateSupplier, isPending: isUpdating } = useUpdateSupplier();
  const isPending = isCreating || isUpdating;

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<SupplierFormData>({
    resolver: zodResolver(supplierSchema),
    defaultValues: supplier
      ? {
          name: supplier.name,
          contactPerson: supplier.contactPerson,
          email: supplier.email,
          phone: supplier.phone,
          address: supplier.address,
          isActive: supplier.isActive,
        }
      : {},
  });

  const onSubmit = (data: SupplierFormData) => {
    if (isEdit) {
      updateSupplier(
        { id: supplier.id, data: { ...data, isActive: data.isActive ?? true } },
        {
          onSuccess: (res) => {
            if (res.success) onClose();
          },
        },
      );
    } else {
      createSupplier(data, {
        onSuccess: (res) => {
          if (res.success) onClose();
        },
      });
    }
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
      <div>
        <label className={labelClass}>Name</label>
        <input {...register("name")} placeholder="Supplier name" className={inputClass} />
        {errors.name && <p className={errorClass}>{errors.name.message}</p>}
      </div>

      <div>
        <label className={labelClass}>Contact Person</label>
        <input {...register("contactPerson")} placeholder="John Doe" className={inputClass} />
        {errors.contactPerson && <p className={errorClass}>{errors.contactPerson.message}</p>}
      </div>

      <div className="grid grid-cols-2 gap-4">
        <div>
          <label className={labelClass}>Email</label>
          <input
            {...register("email")}
            type="email"
            placeholder="info@supplier.com"
            className={inputClass}
          />
          {errors.email && <p className={errorClass}>{errors.email.message}</p>}
        </div>
        <div>
          <label className={labelClass}>Phone</label>
          <input {...register("phone")} placeholder="05321234567" className={inputClass} />
          {errors.phone && <p className={errorClass}>{errors.phone.message}</p>}
        </div>
      </div>

      <div>
        <label className={labelClass}>Address</label>
        <textarea
          {...register("address")}
          placeholder="Full address"
          rows={2}
          className={inputClass}
        />
        {errors.address && <p className={errorClass}>{errors.address.message}</p>}
      </div>

      {isEdit && (
        <div className="flex items-center gap-2">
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

export default SupplierForm;
