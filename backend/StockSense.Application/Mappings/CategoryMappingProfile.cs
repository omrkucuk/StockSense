using AutoMapper;
using StockSense.Application.DTOs.Categories;
using StockSense.Domain.Entities;

namespace StockSense.Application.Mappings;

public class CategoryMappingProfile : Profile
{
    public CategoryMappingProfile()
    {
        CreateMap<Category, CategoryResponseDto>()
            .ForMember(dest => dest.ParentCategoryName, opt => opt.MapFrom(src =>
                src.ParentCategory != null ? src.ParentCategory.Name : null));
    }
}