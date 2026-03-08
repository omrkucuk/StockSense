using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StockSense.Application.Common.Models;
using StockSense.Application.DTOs.StockMovements;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.StockMovements.Queries.GetStockMovements
{
    public class GetStockMovementsQueryHandler : IRequestHandler<GetStockMovementsQuery, PagedResult<StockMovementResponseDto>>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GetStockMovementsQueryHandler(IMapper mapper, IUnitOfWork uow)
        {
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<PagedResult<StockMovementResponseDto>> Handle(GetStockMovementsQuery request, CancellationToken cancellationToken)
        {
            var query = _uow.StockMovements.Query();

            if (request.ProductId.HasValue)
                query = query.Where(sm => sm.ProductId == request.ProductId.Value);

            if (request.WarehouseId.HasValue)
                query = query.Where(sm => sm.WarehouseId == request.WarehouseId.Value);

            if(request.MovementType.HasValue)
                query = query.Where(sm => sm.MovementType == request.MovementType.Value);

            if (request.StartDate.HasValue)
                query = query.Where(sm => sm.CreatedAt >= request.StartDate);

            if (request.EndDate.HasValue)
                query = query.Where(sm => sm.CreatedAt <= request.EndDate);

            var totalCount = query.Count();

            var items = query
                .Include(sm => sm.Product)
                .Include(sm => sm.Warehouse)
                .OrderByDescending(sm => sm.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var mapped = _mapper.Map<List<StockMovementResponseDto>>(items);

            return PagedResult<StockMovementResponseDto>.Create(mapped, totalCount, request.PageNumber, request.PageSize);
        }
    }
}
