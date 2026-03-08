using MediatR;
using StockSense.Domain.Entities;
using StockSense.Domain.Enums;
using StockSense.Domain.Exceptions;
using StockSense.Domain.Interfaces;
using StockSense.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.PurchaseRequests.Commands.ApprovePurchaseRequest
{
    public class ApprovePurchaseRequestCommandHandler : IRequestHandler<ApprovePurchaseRequestCommand, bool>
    {
        private readonly IUnitOfWork _uow;
        private readonly ICurrentUserService _currentUser;

        public ApprovePurchaseRequestCommandHandler(ICurrentUserService currentUser, IUnitOfWork uow)
        {
            _currentUser = currentUser;
            _uow = uow;
        }

        public async Task<bool> Handle(ApprovePurchaseRequestCommand request, CancellationToken cancellationToken)
        {
            var purchaseRequest = await _uow.PurchaseRequests.GetByIdAsync(request.Id)
            ?? throw new NotFoundException(nameof(PurchaseRequest), request.Id);

            if (purchaseRequest.Status != PurchaseRequestStatus.Pending)
                throw new BusinessException("Only pending purchase requests can be approved.");

            purchaseRequest.Status = PurchaseRequestStatus.Approved;
            purchaseRequest.ApprovedBy = _currentUser.UserName;
            purchaseRequest.ApprovedAt = DateTime.UtcNow;
            purchaseRequest.UpdatedAt = DateTime.UtcNow;

            _uow.PurchaseRequests.Update(purchaseRequest);
            await _uow.SaveChangesAsync();

            return true;
        }
    }
}
