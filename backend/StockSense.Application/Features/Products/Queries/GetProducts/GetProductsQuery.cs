using MediatR;
using StockSense.Application.Common.Models;
using StockSense.Application.DTOs.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Products.Queries.GetProducts
{
    public class GetProductsQuery : IRequest<PagedResult<ProductResponseDto>>
    {
        public string? Search { get; init; }
        public Guid? CategoryId { get; init; }
        public Guid? SupplierId { get; init; }
        public bool? IsActive { get; init; }
        public bool? OnlyLowStock { get; init; }
        public int PageNumber { get; init; } = 1;
        public int PageSize { get; init; } = 10;
    }
}
