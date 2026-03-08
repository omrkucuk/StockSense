using MediatR;
using StockSense.Domain.Entities;
using StockSense.Domain.Exceptions;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Products.Commands.DeleteProduct
{
    public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public DeleteProductCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var product = await _uow.Products.GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(Product), request.Id);

            var hasMovements = await _uow.StockMovements.AnyAsync(sm => sm.ProductId == request.Id);
            if (hasMovements)
                throw new BusinessException("Cannot delete product with existing stock movements.");

            product.IsDeleted = true;
            product.UpdatedAt = DateTime.UtcNow;

            _uow.Products.Update(product);
            await _uow.SaveChangesAsync();

            return true;
        }
    }
}
