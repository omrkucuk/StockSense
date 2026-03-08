using MediatR;
using StockSense.Domain.Entities;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Warehouses.Commands.CreateWarehouse
{
    public class CreateWarehouseCommandHandler : IRequestHandler<CreateWarehouseCommand, Guid>
    {
        private readonly IUnitOfWork _uow;

        public CreateWarehouseCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Guid> Handle(CreateWarehouseCommand request, CancellationToken cancellationToken)
        {
            var nameExists = await _uow.Warehouses.AnyAsync(w => w.Name == request.Name && !w.IsDeleted);
            if (nameExists)
            {
                throw new InvalidOperationException($"A warehouse with the name '{request.Name}' already exists.");
            }

            var warehouse = new Warehouse
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Location = request.Location,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _uow.Warehouses.AddAsync(warehouse);
            await _uow.SaveChangesAsync();

            return warehouse.Id;
        }
    }
}
