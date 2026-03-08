using AutoMapper;
using MediatR;
using StockSense.Application.Common.Models;
using StockSense.Application.DTOs.Suppliers;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Suppliers.Queries.GetSuppliers
{
    public class GetSuppliersQueryHandler : IRequestHandler<GetSuppliersQuery, PagedResult<SupplierResponseDto>>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GetSuppliersQueryHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<PagedResult<SupplierResponseDto>> Handle(GetSuppliersQuery request, CancellationToken cancellationToken)
        {
            var query = _uow.Suppliers.Query()
                .Where(s => !s.IsDeleted);

            if (!string.IsNullOrEmpty(request.Search))
            {
                query = query.Where(s => 
                s.Name.Contains(request.Search) ||
                s.Email.Contains(request.Search) ||
                s.ContactPerson.Contains(request.Search));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(s => s.IsActive == request.IsActive.Value);
            }

            var totalCount = query.Count();

            var items = query
                .OrderBy(s => s.Name)
                .Skip((request.PageNumber - 1) * request.PageSize)
                .Take(request.PageSize)
                .ToList();

            var mapped = _mapper.Map<List<SupplierResponseDto>>(items);

            return PagedResult<SupplierResponseDto>.Create(mapped, totalCount, request.PageNumber, request.PageSize);
        }
    }
}
