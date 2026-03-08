using MediatR;
using StockSense.Domain.Exceptions;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Suppliers.Commands.UpdateSuppliers
{
    public class UpdateSupplierCommandHandler : IRequestHandler<UpdateSupplierCommand, bool>
    {
        private readonly IUnitOfWork _uow;

        public UpdateSupplierCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<bool> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
        {
            var supplier = await _uow.Suppliers.GetByIdAsync(request.Id);

            if (supplier == null)
            {
                return false;
            }

            var emailExists = await _uow.Suppliers.AnyAsync(s =>
            s.Email == request.Email && s.Id != request.Id && !s.IsDeleted);
            if (emailExists)
                throw new ConflictException($"Supplier with email '{request.Email}' already exists.");

            supplier.Name = request.Name;
            supplier.ContactPerson = request.ContactPerson;
            supplier.Email = request.Email;
            supplier.Phone = request.Phone;
            supplier.Address = request.Address;
            supplier.IsActive = request.IsActive;
            supplier.UpdatedAt = DateTime.UtcNow;

            _uow.Suppliers.Update(supplier);
            await _uow.SaveChangesAsync();

            return true;
        }
    }
}
