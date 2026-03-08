using MediatR;
using StockSense.Domain.Entities;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Suppliers.Commands.CreateSuppliers
{
    public class CreateSupplierCommandHandler : IRequestHandler<CreateSupplierCommand, Guid>
    {
        private readonly IUnitOfWork _uow;

        public CreateSupplierCommandHandler(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<Guid> Handle(CreateSupplierCommand request, CancellationToken cancellationToken)
        {
            var emailExists = await _uow.Suppliers.AnyAsync(s => s.Email == request.Email && !s.IsDeleted);
            if(emailExists)
            {
                throw new Exception("A supplier with the same email already exists.");
            }

            var supplier = new Supplier
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                ContactPerson = request.ContactPerson,
                Email = request.Email,
                Phone = request.Phone,
                Address = request.Address,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _uow.Suppliers.AddAsync(supplier);
            await _uow.SaveChangesAsync();

            return supplier.Id;
        }
    }
}
