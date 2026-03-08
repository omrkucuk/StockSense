using AutoMapper;
using MediatR;
using StockSense.Application.DTOs.Categories;
using StockSense.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Categories.Queries.GetCategories
{
    public class GetCategoriesQueryHandler : IRequestHandler<GetCategoriesQuery, List<CategoryResponseDto>>
    {
        private readonly IUnitOfWork _uow;
        private readonly IMapper _mapper;

        public GetCategoriesQueryHandler(IUnitOfWork uow, IMapper mapper)
        {
            _uow = uow;
            _mapper = mapper;
        }

        public async Task<List<CategoryResponseDto>> Handle(GetCategoriesQuery request, CancellationToken cancellationToken)
        {
            var categories = request.OnlyRoots
            ? await _uow.Categories.GetRootCategoriesAsync()
            : await _uow.Categories.GetWithSubCategoriesAsync();

            return _mapper.Map<List<CategoryResponseDto>>(categories);
        }
    }
}
