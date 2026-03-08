using StockSense.Domain.Entities;
using StockSense.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Domain.Interfaces.Repositories
{
    public interface IPurchaseRequestRepository : IGenericRepository<PurchaseRequest>
    {
        Task<PurchaseRequest?> GetWithItemsAsync(Guid id);
        Task<IEnumerable<PurchaseRequest>> GetByStatusAsync(PurchaseRequestStatus status);
        Task<IEnumerable<PurchaseRequest>> GetBySupplierIdAsync(Guid supplierId);
    }
}
