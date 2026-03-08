using MediatR;
using StockSense.Application.DTOs.Suppliers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Suppliers.Queries.GetSupplierById
{
    public record GetSupplierByIdQuery : IRequest<SupplierResponseDto>
    {
        public Guid Id { get; set; }

        public GetSupplierByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
