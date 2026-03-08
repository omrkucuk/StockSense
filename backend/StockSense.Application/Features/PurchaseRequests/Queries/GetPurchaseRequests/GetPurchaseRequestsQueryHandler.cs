using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StockSense.Application.Common.Models;
using StockSense.Application.DTOs.PurchaseRequests;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.PurchaseRequests.Queries.GetPurchaseRequests
{
    public class GetPurchaseRequestsQueryHandler : IRequestHandler<GetPurchaseRequestsQuery, PagedResult<PurchaseRequestResponseDto>>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GetPurchaseRequestsQueryHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<PagedResult<PurchaseRequestResponseDto>> Handle(GetPurchaseRequestsQuery request, CancellationToken cancellationToken)
        {
            var query = _uow.PurchaseRequests.Query()
                .Where(pr => !pr.IsDeleted);

            if (request.SupplierId.HasValue)
                query = query.Where(pr => pr.SupplierId == request.SupplierId);

            if (request.Status.HasValue)
                query = query.Where(pr => pr.Status == request.Status);

            var totalCount = query.Count();

            var items = query
                .Include(pr => pr.Supplier)
                .Include(pr => pr.PurchaseRequestItems)
                    .ThenInclude(i => i.Product)
                .OrderByDescending(pr => pr.CreatedAt)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var mapped = _mapper.Map<List<PurchaseRequestResponseDto>>(items);

            return PagedResult<PurchaseRequestResponseDto>.Create(mapped, totalCount, request.PageNumber, request.PageSize);
        }
    }
}
