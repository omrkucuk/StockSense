import { useState } from "react";
import { Plus, Check, X, ChevronDown, ChevronUp } from "lucide-react";
import {
  usePurchaseRequests,
  useApprovePurchaseRequest,
  useRejectPurchaseRequest,
} from "../../hooks/usePurchaseRequests";
import { PurchaseRequestStatus } from "../../types/purchaseRequest.types";
import { formatCurrency } from "../../utils/formatCurrency";
import { formatDate } from "../../utils/formatDate";
import Modal from "../../components/common/Modal";
import ConfirmDialog from "../../components/common/ConfirmDialog";
import Pagination from "../../components/common/Pagination";
import Badge from "../../components/common/Badge";
import PurchaseRequestForm from "./PurchaseRequestForm";
import { useProducts } from "../../hooks/useProducts";
import { useSuppliers } from "../../hooks/useSuppliers";

const statusConfig = (status: number) => {
  switch (status) {
    case PurchaseRequestStatus.Pending:
      return { label: "Pending", variant: "yellow" as const };
    case PurchaseRequestStatus.Approved:
      return { label: "Approved", variant: "green" as const };
    case PurchaseRequestStatus.Rejected:
      return { label: "Rejected", variant: "red" as const };
    case PurchaseRequestStatus.Ordered:
      return { label: "Ordered", variant: "blue" as const };
    default:
      return { label: "Unknown", variant: "gray" as const };
  }
};

const PurchaseRequestsPage = () => {
  const [params, setParams] = useState({ pageNumber: 1, pageSize: 10 });
  const [isCreateOpen, setIsCreateOpen] = useState(false);
  const [approveId, setApproveId] = useState<string | null>(null);
  const [rejectId, setRejectId] = useState<string | null>(null);
  const [expandedId, setExpandedId] = useState<string | null>(null);

  const { data, isLoading } = usePurchaseRequests(params);
  const { data: productsRes } = useProducts({ pageSize: 100 });
  const { data: suppliersRes } = useSuppliers({ pageSize: 100 });
  const { mutate: approve, isPending: isApproving } = useApprovePurchaseRequest();
  const { mutate: reject, isPending: isRejecting } = useRejectPurchaseRequest();

  const requests = data?.data?.items ?? [];
  const pagination = data?.data;
  const products = productsRes?.data?.items ?? [];
  const suppliers = suppliersRes?.data?.items ?? [];

  const handleApprove = () => {
    if (!approveId) return;
    approve(approveId, { onSuccess: () => setApproveId(null) });
  };

  const handleReject = () => {
    if (!rejectId) return;
    reject(rejectId, { onSuccess: () => setRejectId(null) });
  };

  const toggleExpand = (id: string) => {
    setExpandedId(expandedId === id ? null : id);
  };

  return (
    <div className="space-y-5">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-xl font-semibold text-white">Purchase Requests</h1>
          <p className="text-sm text-gray-400 mt-0.5">
            {pagination?.totalCount ?? 0} requests total
          </p>
        </div>
        <button
          onClick={() => setIsCreateOpen(true)}
          className="flex items-center gap-2 bg-blue-600 hover:bg-blue-500 text-white text-sm font-medium px-4 py-2 rounded-lg transition-colors"
        >
          <Plus size={16} />
          New Request
        </button>
      </div>

      {/* Table */}
      <div className="bg-gray-900 border border-gray-800 rounded-xl overflow-hidden">
        <table className="w-full">
          <thead>
            <tr className="border-b border-gray-800">
              <th className="w-8 px-4 py-3" />
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Supplier</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Status</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Items</th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">
                Requested By
              </th>
              <th className="text-left text-xs font-medium text-gray-400 px-4 py-3">Date</th>
              <th className="px-4 py-3" />
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr>
                <td colSpan={7} className="text-center py-12">
                  <div className="w-6 h-6 border-2 border-blue-500 border-t-transparent rounded-full animate-spin mx-auto" />
                </td>
              </tr>
            ) : requests.length === 0 ? (
              <tr>
                <td colSpan={7} className="text-center py-12 text-sm text-gray-500">
                  No purchase requests found.
                </td>
              </tr>
            ) : (
              requests.map((request) => {
                const { label, variant } = statusConfig(request.status);
                const isExpanded = expandedId === request.id;
                const isPending = request.status === PurchaseRequestStatus.Pending;

                return (
                  <>
                    <tr
                      key={request.id}
                      className="border-b border-gray-800/50 hover:bg-gray-800/30 transition-colors cursor-pointer"
                      onClick={() => toggleExpand(request.id)}
                    >
                      <td className="px-4 py-3 text-gray-500">
                        {isExpanded ? <ChevronUp size={14} /> : <ChevronDown size={14} />}
                      </td>
                      <td className="px-4 py-3 text-sm font-medium text-gray-100">
                        {request.supplierName}
                      </td>
                      <td className="px-4 py-3">
                        <Badge label={label} variant={variant} />
                      </td>
                      <td className="px-4 py-3 text-sm text-gray-400">
                        {request.items.length} items
                      </td>
                      <td className="px-4 py-3 text-sm text-gray-400">{request.requestedBy}</td>
                      <td className="px-4 py-3 text-sm text-gray-500">
                        {formatDate(request.createdAt)}
                      </td>
                      <td className="px-4 py-3">
                        {isPending && (
                          <div
                            className="flex items-center justify-end gap-1"
                            onClick={(e) => e.stopPropagation()}
                          >
                            <button
                              onClick={() => setApproveId(request.id)}
                              className="p-1.5 text-gray-400 hover:text-emerald-400 hover:bg-gray-800 rounded-lg transition-colors"
                              title="Approve"
                            >
                              <Check size={14} />
                            </button>
                            <button
                              onClick={() => setRejectId(request.id)}
                              className="p-1.5 text-gray-400 hover:text-red-400 hover:bg-gray-800 rounded-lg transition-colors"
                              title="Reject"
                            >
                              <X size={14} />
                            </button>
                          </div>
                        )}
                      </td>
                    </tr>

                    {/* Expanded Items */}
                    {isExpanded && (
                      <tr
                        key={`${request.id}-expanded`}
                        className="border-b border-gray-800/50 bg-gray-800/20"
                      >
                        <td colSpan={7} className="px-8 py-3">
                          <table className="w-full">
                            <thead>
                              <tr>
                                <th className="text-left text-xs font-medium text-gray-500 py-1">
                                  Product
                                </th>
                                <th className="text-left text-xs font-medium text-gray-500 py-1">
                                  SKU
                                </th>
                                <th className="text-right text-xs font-medium text-gray-500 py-1">
                                  Qty
                                </th>
                                <th className="text-right text-xs font-medium text-gray-500 py-1">
                                  Unit Price
                                </th>
                                <th className="text-right text-xs font-medium text-gray-500 py-1">
                                  Total
                                </th>
                              </tr>
                            </thead>
                            <tbody>
                              {request.items.map((item) => (
                                <tr key={item.id}>
                                  <td className="text-sm text-gray-300 py-1">{item.productName}</td>
                                  <td className="text-sm text-gray-500 py-1">{item.productSKU}</td>
                                  <td className="text-sm text-gray-300 py-1 text-right">
                                    {item.requestedQuantity}
                                  </td>
                                  <td className="text-sm text-gray-400 py-1 text-right">
                                    {formatCurrency(item.unitPrice)}
                                  </td>
                                  <td className="text-sm text-gray-200 py-1 text-right">
                                    {formatCurrency(item.totalPrice)}
                                  </td>
                                </tr>
                              ))}
                            </tbody>
                          </table>
                          {request.notes && (
                            <p className="text-xs text-gray-500 mt-2">Note: {request.notes}</p>
                          )}
                        </td>
                      </tr>
                    )}
                  </>
                );
              })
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
        title="New Purchase Request"
        size="lg"
      >
        <PurchaseRequestForm
          products={products}
          suppliers={suppliers}
          onClose={() => setIsCreateOpen(false)}
        />
      </Modal>

      {/* Approve Confirm */}
      <ConfirmDialog
        isOpen={!!approveId}
        onClose={() => setApproveId(null)}
        onConfirm={handleApprove}
        title="Approve Request"
        message="Are you sure you want to approve this purchase request?"
        isPending={isApproving}
      />

      {/* Reject Confirm */}
      <ConfirmDialog
        isOpen={!!rejectId}
        onClose={() => setRejectId(null)}
        onConfirm={handleReject}
        title="Reject Request"
        message="Are you sure you want to reject this purchase request?"
        isPending={isRejecting}
      />
    </div>
  );
};

export default PurchaseRequestsPage;
