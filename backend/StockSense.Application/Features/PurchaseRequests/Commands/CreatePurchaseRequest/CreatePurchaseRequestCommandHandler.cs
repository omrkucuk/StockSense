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

namespace StockSense.Application.Features.PurchaseRequests.Commands.CreatePurchaseRequest
{
    public class CreatePurchaseRequestCommandHandler : IRequestHandler<CreatePurchaseRequestCommand, Guid>
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUserService _currentUser;

        public CreatePurchaseRequestCommandHandler(ICurrentUserService currentUser, IUnitOfWork uow)
        {
            _currentUser = currentUser;
            _uow = uow;
        }

        public async Task<Guid> Handle(CreatePurchaseRequestCommand request, CancellationToken cancellationToken)
        {
            var supplierExists = await _uow.Suppliers.AnyAsync(s => s.Id == request.SupplierId && !s.IsDeleted);
            if (!supplierExists)
                throw new Exception("Supplier not found.");

            foreach (var item in request.Items)
            {
                var productExists = await _uow.Products.AnyAsync(p => p.Id == item.ProductId && !p.IsDeleted);
                if (!productExists)
                    throw new Exception($"Product with ID {item.ProductId} not found.");
            }

            var purchaseRequest = new PurchaseRequest
            {
                Id = Guid.NewGuid(),
                SupplierId = request.SupplierId,
                RequestedBy = _currentUser.UserName,
                Status = PurchaseRequestStatus.Pending,
                Note = request.Note,
                CreatedAt = DateTime.UtcNow,
                PurchaseRequestItems = request.Items.Select(i => new PurchaseRequestItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = i.ProductId,
                    RequestedQuantity = i.RequestedQuantity,
                    UnitPrice = i.UnitPrice,
                    CreatedAt = DateTime.UtcNow
                }).ToList()
            };

            await _uow.PurchaseRequests.AddAsync(purchaseRequest);
            await _uow.SaveChangesAsync();

            return purchaseRequest.Id;
        }
    }
}
