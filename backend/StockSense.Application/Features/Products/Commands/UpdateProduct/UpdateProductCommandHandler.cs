using MediatR;
using StockSense.Domain.Entities;
using StockSense.Domain.Exceptions;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Products.Commands.UpdateProduct
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public UpdateProductCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _uow.Products.GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Product), request.Id);

            if (request.Barcode != null && request.Barcode != product.Barcode)
            {
                var barcodeExists = await _uow.Products.AnyAsync(p => p.Barcode == request.Barcode && p.Id != request.Id);
                if (barcodeExists)
                    throw new ConflictException($"Barcode '{request.Barcode}' is already in use.");
            }

            product.Name = request.Name;
            product.Barcode = request.Barcode;
            product.Description = request.Description;
            product.UnitPrice = request.UnitPrice;
            product.CriticalStockLevel = request.CriticalStockLevel;
            product.CategoryId = request.CategoryId;
            product.SupplierId = request.SupplierId;
            product.IsActive = request.IsActive;
            product.UpdatedAt = DateTime.UtcNow;

            _uow.Products.Update(product);
            await _uow.SaveChangesAsync();

            return true;
        }
    }
}
