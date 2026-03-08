using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Products.Commands.UpdateProduct
{
    public record UpdateProductCommand : IRequest<bool>
    {
        public Guid Id { get; init; }
        public string Name { get; init; } = string.Empty;
        public string? Barcode { get; init; }
        public string? Description { get; init; }
        public decimal UnitPrice { get; init; }
        public int CriticalStockLevel { get; init; }
        public Guid CategoryId { get; init; }
        public Guid SupplierId { get; init; }
        public bool IsActive { get; init; }
    }
}
