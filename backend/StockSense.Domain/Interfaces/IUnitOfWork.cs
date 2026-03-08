using StockSense.Domain.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository Products { get; }
        IStockMovementRepository StockMovements { get; }
        IStockLevelRepository StockLevels { get; }
        ISupplierRepository Suppliers { get; }
        ICategoryRepository Categories { get; }
        IPurchaseRequestRepository PurchaseRequests { get; }
        IWarehouseRepository Warehouses { get; }
        //IUserRepository Users { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
