using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using StockSense.Application.DTOs.Warehouses;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Warehouses.Queries.GetWarehouses
{
    public class GetWarehousesQueryHandler : IRequestHandler<GetWarehousesQuery, List<WarehouseResponseDto>>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GetWarehousesQueryHandler(IMapper mapper, IUnitOfWork uow)
        {
            _mapper = mapper;
            _uow = uow;
        }

        public async Task<List<WarehouseResponseDto>> Handle(GetWarehousesQuery request, CancellationToken cancellationToken)
        {
            var warehouses = _uow.Warehouses.Query()
            .Include(w => w.StockLevels)
            .ThenInclude(sl => sl.Product)
            .Where(w => !w.IsDeleted)
            .ToList();

            return _mapper.Map<List<WarehouseResponseDto>>(warehouses);
        }
    }
}
