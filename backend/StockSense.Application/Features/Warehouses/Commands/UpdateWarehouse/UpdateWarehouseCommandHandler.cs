using MediatR;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Warehouses.Commands.UpdateWarehouse
{
    public class UpdateWarehouseCommandHandler : IRequestHandler<UpdateWarehouseCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public UpdateWarehouseCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(UpdateWarehouseCommand request, CancellationToken cancellationToken)
        {
            var warehouse = await _uow.Warehouses.GetByIdAsync(request.Id);
            if (warehouse == null)
            {
                throw new KeyNotFoundException($"Warehouse with ID '{request.Id}' not found.");
            }

            var nameExists = await _uow.Warehouses.AnyAsync(w => w.Name == request.Name && !w.IsDeleted);
            if (nameExists)
            {
                throw new InvalidOperationException($"A warehouse with the name '{request.Name}' already exists.");
            }

            warehouse.Name = request.Name;
            warehouse.Location = request.Location;
            warehouse.IsActive = request.IsActive;
            warehouse.UpdatedAt = DateTime.UtcNow;

            _uow.Warehouses.Update(warehouse);
            await _uow.SaveChangesAsync();

            return true;
        }
    }
}
