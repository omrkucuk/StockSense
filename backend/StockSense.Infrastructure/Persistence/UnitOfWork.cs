using Microsoft.EntityFrameworkCore.Storage;
using StockSense.Domain.Interfaces;
using StockSense.Domain.Interfaces.Repositories;
using StockSense.Infrastructure.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {

        private readonly AppDbContext _context;
        private IDbContextTransaction _transaction;

        public IProductRepository Products { get; }
        public IStockMovementRepository StockMovements { get; }
        public IStockLevelRepository StockLevels { get; }
        public ISupplierRepository Suppliers { get; }
        public ICategoryRepository Categories { get; }
        public IPurchaseRequestRepository PurchaseRequests { get; }
        public IWarehouseRepository Warehouses { get; }

        public UnitOfWork(AppDbContext context, IProductRepository products, IStockMovementRepository stockMovements, IStockLevelRepository stockLevels, ISupplierRepository suppliers, ICategoryRepository categories, IPurchaseRequestRepository purchaseRequests, IWarehouseRepository warehouses)
        {
            _context = context;
            Products = products;
            StockMovements = stockMovements;
            StockLevels = stockLevels;
            Suppliers = suppliers;
            Categories = categories;
            PurchaseRequests = purchaseRequests;
            Warehouses = warehouses;
        }

        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        public async Task CommitTransactionAsync()
        {
            if(_transaction != null)
            {
                await _transaction.CommitAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _context?.Dispose();
        }

        public async Task RollbackTransactionAsync()
        {
            if(_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
