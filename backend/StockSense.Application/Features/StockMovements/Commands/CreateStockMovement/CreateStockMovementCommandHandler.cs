using MediatR;
using StockSense.Domain.Entities;
using StockSense.Domain.Enums;
using StockSense.Domain.Interfaces;
using StockSense.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.StockMovements.Commands.CreateStockMovement
{
    public class CreateStockMovementCommandHandler : IRequestHandler<CreateStockMovementCommand, Guid>
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUserService _currentUser;

        public CreateStockMovementCommandHandler(IUnitOfWork uow, ICurrentUserService currentUser)
        {
            _uow = uow;
            _currentUser = currentUser;
        }

        public async Task<Guid> Handle(CreateStockMovementCommand request, CancellationToken cancellationToken)
        {
            var product = await _uow.Products.GetByIdAsync(request.ProductId);
            if (product == null)
                throw new Exception("Product not found.");

            var warehouseExists = await _uow.Warehouses.AnyAsync(w => w.Id == request.WarehouseId && !w.IsDeleted);
            if (!warehouseExists)
                throw new Exception("Warehouse not found.");

            var stockLevel = await _uow.StockLevels.GetByProductAndWarehouseAsync(request.ProductId, request.WarehouseId);

            if(request.MovementType == MovementType.StockOut)
            {
                if(stockLevel == null || stockLevel.AvailableQuantity < request.Quantity)
                    throw new Exception("Insufficient stock for the requested movement.");
            }

            await _uow.BeginTransactionAsync();
            try
            {
                // Stok hareketi oluştur
                var movement = new StockMovement
                {
                    Id = Guid.NewGuid(),
                    ProductId = request.ProductId,
                    WarehouseId = request.WarehouseId,
                    MovementType = request.MovementType,
                    Quantity = request.Quantity,
                    UnitPrice = request.UnitPrice,
                    ReferenceNo = request.ReferenceNo,
                    Note = request.Note,
                    CreatedBy = _currentUser.UserName,
                    CreatedAt = DateTime.UtcNow
                };

                await _uow.StockMovements.AddAsync(movement);

                // Stok seviyesini güncelle
                if (stockLevel == null)
                {
                    stockLevel = new StockLevel
                    {
                        Id = Guid.NewGuid(),
                        ProductId = request.ProductId,
                        WarehouseId = request.WarehouseId,
                        CurrentQuantity = 0,
                        ReservedQuantity = 0,
                        CreatedAt = DateTime.UtcNow
                    };

                    // StockIn/Out miktarını burada set et
                    if (request.MovementType == MovementType.StockIn)
                        stockLevel.CurrentQuantity = request.Quantity;
                    else if (request.MovementType == MovementType.StockOut)
                        stockLevel.CurrentQuantity = -request.Quantity;

                    stockLevel.UpdatedAt = DateTime.UtcNow;
                    await _uow.StockLevels.AddAsync(stockLevel);  // sadece Add
                }
                else
                {
                    // Mevcut stockLevel — güncelle
                    if (request.MovementType == MovementType.StockIn)
                        stockLevel.CurrentQuantity += request.Quantity;
                    else if (request.MovementType == MovementType.StockOut)
                        stockLevel.CurrentQuantity -= request.Quantity;

                    stockLevel.UpdatedAt = DateTime.UtcNow;
                    _uow.StockLevels.Update(stockLevel);  // sadece Update
                }

                await _uow.SaveChangesAsync();
                await _uow.CommitTransactionAsync();

                return movement.Id;

            }
            catch (Exception)
            {

                await _uow.RollbackTransactionAsync();
                throw;
            }
        }
    }
}
