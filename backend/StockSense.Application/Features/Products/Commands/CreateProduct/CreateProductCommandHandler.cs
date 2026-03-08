using MediatR;
using StockSense.Domain.Entities;
using StockSense.Domain.Exceptions;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Products.Commands.CreateProduct
{
    public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
    {
        private readonly IUnitOfWork _uow;

        public CreateProductCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            var skuExists = await _uow.Products.AnyAsync(p => p.SKU == request.SKU);
            if (skuExists)
                throw new ConflictException($"SKU '{request.SKU}' is already in use.");

            if (request.Barcode != null)
            {
                var barcodeExists = await _uow.Products.AnyAsync(p => p.Barcode == request.Barcode);
                if (barcodeExists)
                    throw new ConflictException($"Barcode '{request.Barcode}' is already in use.");
            }

            var categoryExists = await _uow.Categories.AnyAsync(c => c.Id == request.CategoryId && !c.IsDeleted);
            if (!categoryExists)
                throw new NotFoundException(nameof(Category), request.CategoryId);

            var supplierExists = await _uow.Suppliers.AnyAsync(s => s.Id == request.SupplierId && !s.IsDeleted);
            if (!supplierExists)
                throw new NotFoundException(nameof(Supplier), request.SupplierId);

            var product = new Product
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                SKU = request.SKU,
                Barcode = request.Barcode,
                Description = request.Description,
                UnitPrice = request.UnitPrice,
                CriticalStockLevel = request.CriticalStockLevel,
                CategoryId = request.CategoryId,
                SupplierId = request.SupplierId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _uow.Products.AddAsync(product);
            await _uow.SaveChangesAsync();

            return product.Id;
        }
    }
}
