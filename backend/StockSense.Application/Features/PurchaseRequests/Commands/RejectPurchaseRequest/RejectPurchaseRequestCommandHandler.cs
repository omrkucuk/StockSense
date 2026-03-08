using MediatR;
using StockSense.Domain.Entities;
using StockSense.Domain.Enums;
using StockSense.Domain.Exceptions;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.PurchaseRequests.Commands.RejectPurchaseRequest
{
    public class RejectPurchaseRequestCommandHandler : IRequestHandler<RejectPurchaseRequestCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public RejectPurchaseRequestCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(RejectPurchaseRequestCommand request, CancellationToken cancellationToken)
        {
            var purchaseRequest = await _uow.PurchaseRequests.GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(PurchaseRequest), request.Id);

            if (purchaseRequest.Status != PurchaseRequestStatus.Pending)
                throw new BusinessException("Only pending purchase requests can be rejected.");

            purchaseRequest.Status = PurchaseRequestStatus.Rejected;
            purchaseRequest.Note = request.RejectionNote ?? purchaseRequest.Note;
            purchaseRequest.UpdatedAt = DateTime.UtcNow;

            _uow.PurchaseRequests.Update(purchaseRequest);
            await _uow.SaveChangesAsync();

            return true;
        }
    }
}
