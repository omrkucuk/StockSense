using MediatR;
using StockSense.Application.DTOs.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockSense.Application.Features.Categories.Queries.GetCategories
{
    public record GetCategoriesQuery : IRequest<List<CategoryResponseDto>>
    {
        public bool OnlyRoots { get; init; } = false;
    }
}
