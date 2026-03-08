using MediatR;
using StockSense.Domain.Exceptions;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Suppliers.Commands.DeleteSuppliers
{
    public class DeleteSupplierCommandHandler : IRequestHandler<DeleteSupplierCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public DeleteSupplierCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
        {
            var supplier = await _uow.Suppliers.GetByIdAsync(request.Id);
            if (supplier == null || supplier.IsDeleted)
                throw new BusinessException("Supplier not found.");

            var hasProducts = await _uow.Products.AnyAsync(p => p.SupplierId == request.Id && !p.IsDeleted);
            if (hasProducts)
                throw new BusinessException("Cannot delete supplier with existing products.");

            supplier.IsDeleted = true;
            supplier.UpdatedAt = DateTime.UtcNow;

            _uow.Suppliers.Update(supplier);
            await _uow.SaveChangesAsync();

            return true;
        }
    }
}
