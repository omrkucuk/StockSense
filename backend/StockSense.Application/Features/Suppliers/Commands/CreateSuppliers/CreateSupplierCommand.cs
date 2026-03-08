using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Suppliers.Commands.CreateSuppliers
{
    public record CreateSupplierCommand : IRequest<Guid>
    {
        public string Name { get; init; } = string.Empty;
        public string ContactPerson { get; init; } = string.Empty;
        public string Email { get; init; } = string.Empty;
        public string Phone { get; init; } = string.Empty;
        public string? Address { get; init; }
    }
}
