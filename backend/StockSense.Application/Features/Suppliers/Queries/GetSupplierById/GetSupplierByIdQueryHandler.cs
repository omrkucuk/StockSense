using AutoMapper;
using MediatR;
using StockSense.Application.DTOs.Suppliers;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Suppliers.Queries.GetSupplierById
{
    public class GetSupplierByIdQueryHandler : IRequestHandler<GetSupplierByIdQuery, SupplierResponseDto>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GetSupplierByIdQueryHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<SupplierResponseDto> Handle(GetSupplierByIdQuery request, CancellationToken cancellationToken)
        {
            var supplier = await _uow.Suppliers.GetByIdAsync(request.Id);
            if (supplier == null) {
                throw new KeyNotFoundException($"Supplier with ID {request.Id} not found.");
            }

            return _mapper.Map<SupplierResponseDto>(supplier);
        }
    }
}
