using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StockSense.Application.Common.Models;
using StockSense.Application.DTOs.Products;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Products.Queries.GetProducts
{
    public class GetProductsQueryHandler : IRequestHandler<GetProductsQuery, PagedResult<ProductResponseDto>>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GetProductsQueryHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<PagedResult<ProductResponseDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
        {
            var query = _uow.Products.Query()
            .Where(p => !p.IsDeleted);

            if (!string.IsNullOrWhiteSpace(request.Search))
                query = query.Where(p =>
                    p.Name.Contains(request.Search) ||
                    p.SKU.Contains(request.Search) ||
                    (p.Barcode != null && p.Barcode.Contains(request.Search)));

            if (request.CategoryId.HasValue)
                query = query.Where(p => p.CategoryId == request.CategoryId);

            if (request.SupplierId.HasValue)
                query = query.Where(p => p.SupplierId == request.SupplierId);

            if (request.IsActive.HasValue)
                query = query.Where(p => p.IsActive == request.IsActive);

            if (request.OnlyLowStock == true)
                query = query.Where(p =>
                    p.StockLevels.Sum(sl => sl.CurrentQuantity) <= p.CriticalStockLevel);

            var totalCount = query.Count();

            var items = query
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .Include(p => p.StockLevels)
                .OrderBy(p => p.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var mapped = _mapper.Map<List<ProductResponseDto>>(items);

            return PagedResult<ProductResponseDto>.Create(mapped, totalCount, request.PageNumber, request.PageSize);
        }
    }
}
