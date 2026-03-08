using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Suppliers.Commands.DeleteSuppliers
{
    public record DeleteSupplierCommand : IRequest<bool>
    {
        public Guid Id { get; set; }

        public DeleteSupplierCommand(Guid id)
        {
            Id = id;
        }
    }
}
