using MediatR;
using StockSense.Application.DTOs.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Products.Queries.GetProductById
{
    public record GetProductByIdQuery : IRequest<ProductResponseDto>
    {
        public Guid Id { get; set; }

        public GetProductByIdQuery(Guid ıd)
        {
            Id = ıd;
        }
    }
}
